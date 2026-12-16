using System.Globalization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PatiKlinik.Data;
using PatiKlinik.Services;

// ondalik sayilar (4.5 kg gibi) her bilgisayarda nokta ile okunsun
CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<KlinikContext>(ayar =>
    ayar.UseSqlite(builder.Configuration.GetConnectionString("Klinik")));

// uyelik sistemi. admin sifresi "sau" oldugu icin sifre kurallarini gevsettik
builder.Services.AddIdentity<IdentityUser, IdentityRole>(ayar =>
    {
        ayar.Password.RequiredLength = 3;
        ayar.Password.RequireDigit = false;
        ayar.Password.RequireLowercase = false;
        ayar.Password.RequireUppercase = false;
        ayar.Password.RequireNonAlphanumeric = false;
    })
    .AddEntityFrameworkStores<KlinikContext>();

// randevu kurallari tek yerde: MVC, API ve MCP ayni servisi kullanir
builder.Services.AddScoped<RandevuServisi>();

// MCP sunucusu: Mcp/KlinikAraclari.cs icindeki araclari /mcp adresinde yayinlar
builder.Services.AddHttpContextAccessor();
builder.Services.AddMcpServer().WithHttpTransport().WithToolsFromAssembly();

builder.Services.ConfigureApplicationCookie(ayar =>
{
    ayar.LoginPath = "/Hesap/Giris";
    ayar.AccessDeniedPath = "/Hesap/Yetkisiz";

    // API ve MCP giris sayfasina yonlendirilmez, 401 / 403 doner
    ayar.Events.OnRedirectToLogin = c =>
    {
        if (ApiMi(c.Request)) c.Response.StatusCode = 401;
        else c.Response.Redirect(c.RedirectUri);
        return Task.CompletedTask;
    };
    ayar.Events.OnRedirectToAccessDenied = c =>
    {
        if (ApiMi(c.Request)) c.Response.StatusCode = 403;
        else c.Response.Redirect(c.RedirectUri);
        return Task.CompletedTask;
    };
});

var app = builder.Build();

using (var kapsam = app.Services.CreateScope())
{
    await Hazirlik.Calistir(kapsam.ServiceProvider, builder.Configuration["AdminEposta"]!);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.Use(BasicGiris.Kontrol);
app.UseAuthorization();

app.MapStaticAssets();

app.MapMcp("/mcp").RequireAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();

static bool ApiMi(HttpRequest istek) =>
    istek.Path.StartsWithSegments("/api") || istek.Path.StartsWithSegments("/mcp");
