using HastaneRandevuSistemi.Models.Base;
using System.Security.Claims;
using HastaneRandevuSistemi.Data;
using HastaneRandevuSistemi.Models.Randevular;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HastaneRandevuSistemi.Controllers
{
    // Hastaların randevu alma işlemleri
    [Authorize(Roles = "Hasta")]
    public class RandevuController : Controller
    {
        private readonly HastaneContext _db;

        public RandevuController(HastaneContext db)
        {
            _db = db;
        }

        // Hastanın aldığı randevular ve onay durumları
        public IActionResult Randevularim()
        {
            int hastaId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var randevular = _db.Randevular
                .AsNoTracking()   // sadece listeleme yapıldığı için takip gerekmez
                .Include(r => r.Calisan)
                .Include(r => r.Hizmet).ThenInclude(h => h.Bolum).ThenInclude(b => b.Sube)
                .Where(r => r.HastaId == hastaId)
                .OrderBy(r => r.Baslangic)
                .ToList();
            return View(randevular);
        }

        // 1. adım: hizmet seçilir. 2. adım (hizmetId gelince): çalışan, tarih ve saat seçilir.
        public IActionResult Al(int? hizmetId)
        {
            ViewBag.Hizmetler = _db.Hizmetler
                .Include(h => h.Bolum).ThenInclude(b => b.Sube)
                .ToList();

            if (hizmetId != null)
            {
                ViewBag.SeciliHizmet = _db.Hizmetler.Find(hizmetId);
                ViewBag.Calisanlar = _db.Calisanlar
                    .Include(c => c.UygunlukDilimleri)
                    .Where(c => c.Hizmetler.Any(h => h.Id == hizmetId))
                    .ToList();
            }

            return View();
        }

        // Seçilen çalışan ve gün için 09:00-17:00 arasındaki 15 dakikalık boş saatleri döndürür.
        // Geçmiş saatler, çalışanın uygunluk dilimi dışındaki saatler ve çalışanın ya da hastanın
        // başka bir aktif randevusuyla çakışan saatler listeden çıkarılır.
        public IActionResult BosSaatler(int hizmetId, int calisanId, DateOnly tarih)
        {
            const int GunBaslangicDk = 9 * 60;
            const int GunBitisDk = 17 * 60;
            const int AralikDk = 15;

            int hastaId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var hizmet = _db.Hizmetler.Find(hizmetId);
            var calisan = _db.Calisanlar
                .Include(c => c.UygunlukDilimleri)
                .FirstOrDefault(c => c.Id == calisanId);

            var bosSaatler = new List<string>();
            if (hizmet == null || calisan == null)
                return Json(bosSaatler);

            var gun = tarih.ToDateTime(TimeOnly.MinValue);
            var oGunkuRandevular = _db.Randevular
                .Where(r => (r.CalisanId == calisanId || r.HastaId == hastaId)
                         && r.Baslangic >= gun && r.Baslangic < gun.AddDays(1))
                .ToList();

            for (int dakika = GunBaslangicDk; dakika + hizmet.SureDakika <= GunBitisDk; dakika += AralikDk)
            {
                var baslangic = gun.AddMinutes(dakika);
                var bitis = baslangic.AddMinutes(hizmet.SureDakika);

                if (baslangic <= DateTime.Now)
                    continue;

                if (!calisan.UygunMu(baslangic, bitis))
                    continue;

                if (oGunkuRandevular.Any(r => r.CakisiyorMu(baslangic, bitis)))
                    continue;

                bosSaatler.Add(baslangic.ToString("HH:mm"));
            }

            return Json(bosSaatler);
        }

        [HttpPost]
        public IActionResult Al(int hizmetId, int calisanId, DateOnly tarih, TimeOnly saat, string? hastaNotu)
        {
            int hastaId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var hasta = _db.Hastalar.Find(hastaId);
            var hizmet = _db.Hizmetler.Find(hizmetId);
            var calisan = _db.Calisanlar
                .Include(c => c.Hizmetler)
                .Include(c => c.UygunlukDilimleri)
                .FirstOrDefault(c => c.Id == calisanId);

            // Formdan geçersiz bir id gelirse uygulama hata vermek yerine 404 döner
            if (hasta == null || hizmet == null || calisan == null)
                return NotFound();

            // Hasta notu boşluklardan temizlenir ve 500 karakterle sınırlanır
            hastaNotu = string.IsNullOrWhiteSpace(hastaNotu) ? null : hastaNotu.Trim();
            if (hastaNotu?.Length > 500)
                hastaNotu = hastaNotu[..500];

            try
            {
                // Kurallar (çalışan bu hizmeti veriyor mu, geçmiş tarih mi) Randevu sınıfının içinde kontrol edilir
                var randevu = new Randevu(hasta, calisan, hizmet, tarih.ToDateTime(saat), hastaNotu);

                if (!calisan.UygunMu(randevu.Baslangic, randevu.Bitis))
                    throw new InvalidOperationException("Seçilen çalışan bu gün ve saatte randevu kabul etmiyor.");

                // Çakışma kontrolü: aynı gündeki randevulardan biri bu saatle çakışıyor mu?
                var gun = randevu.Baslangic.Date;
                var oGunkuRandevular = _db.Randevular
                    .Where(r => (r.CalisanId == calisanId || r.HastaId == hastaId)
                             && r.Baslangic >= gun && r.Baslangic < gun.AddDays(1))
                    .ToList();

                if (oGunkuRandevular.Any(r => r.CalisanId == calisanId && r.CakisiyorMu(randevu.Baslangic, randevu.Bitis)))
                    throw new InvalidOperationException("Seçilen çalışanın bu saatte başka bir randevusu var.");

                if (oGunkuRandevular.Any(r => r.HastaId == hastaId && r.CakisiyorMu(randevu.Baslangic, randevu.Bitis)))
                    throw new InvalidOperationException("Bu saatte zaten başka bir randevunuz var.");

                _db.Randevular.Add(randevu);
                _db.SaveChanges();

                TempData["Basari"] = $"Randevunuz oluşturuldu ve onay bekliyor: {calisan.GorunenAd}, {randevu.Baslangic:dd.MM.yyyy HH:mm}";
            }
            catch (InvalidOperationException hata)
            {
                TempData["Hata"] = hata.Message;
            }

            return RedirectToAction("Al", new { hizmetId });
        }

        [HttpPost]
        public IActionResult IptalEt(int id)
        {
            // Hasta sadece kendi randevusunu iptal edebilir
            int hastaId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var randevu = _db.Randevular.FirstOrDefault(r => r.Id == id && r.HastaId == hastaId);
            if (randevu == null)
                return NotFound();

            try
            {
                randevu.IptalEt();
                _db.SaveChanges();
            }
            catch (InvalidOperationException hata)
            {
                TempData["Hata"] = hata.Message;
            }

            return RedirectToAction("Randevularim");
        }
    }
}
