using System.Globalization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PatiKlinik.Data;

// ondalik sayilar (4.5 kg gibi) her bilgisayarda nokta ile okunsun
CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<KlinikContext>(o =>
    o.UseSqlite(builder.Configuration.GetConnectionString("Klinik")));

// uyelik sistemi. admin sifresi "sau" oldugu icin sifre kurallarini gevsettik
builder.Services.AddIdentity<IdentityUser, IdentityRole>(o =>
    {
        o.Password.RequiredLength = 3;
        o.Password.RequireDigit = false;
        o.Password.RequireLowercase = false;
        o.Password.RequireUppercase = false;
        o.Password.RequireNonAlphanumeric = false;
    })
    .AddEntityFrameworkStores<KlinikContext>();

builder.Services.ConfigureApplicationCookie(o =>
{
    o.LoginPath = "/Hesap/Giris";
    o.AccessDeniedPath = "/Hesap/Yetkisiz";
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    await Hazirlik.Calistir(scope.ServiceProvider, builder.Configuration["AdminEposta"]!);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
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
