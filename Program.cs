using HastaneRandevuSistemi.Data;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Tüm POST isteklerinde CSRF (antiforgery) token kontrolü yapılır
builder.Services.AddControllersWithViews(options =>
    options.Filters.Add(new Microsoft.AspNetCore.Mvc.AutoValidateAntiforgeryTokenAttribute()));
builder.Services.AddDbContext<HastaneContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Hastane")));

// Çerez (cookie) ile giriş sistemi
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Hesap/Giris";
        options.AccessDeniedPath = "/Hesap/YetkisizErisim";
        options.Cookie.Name = "HastaneRandevu.Oturum";
        options.Cookie.HttpOnly = true;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);   // oturum 8 saat sonra kapanır
        options.SlidingExpiration = true;                  // kullanıcı aktifse süre uzar
    });

var app = builder.Build();

// Veritabanı yoksa oluştur ve örnek verileri ekle
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<HastaneContext>();
    db.Database.EnsureCreated();
    OrnekVeriler.Ekle(db);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
