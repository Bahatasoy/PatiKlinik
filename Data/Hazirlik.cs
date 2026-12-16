using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace PatiKlinik.Data;

// site her acildiginda calisir: veritabani, roller, admin ve hekim hesaplari hazir mi bakar
public static class Hazirlik
{
    public static async Task Calistir(IServiceProvider sp, string adminMail)
    {
        // veritabani yoksa migration'larla olusturur
        sp.GetRequiredService<KlinikContext>().Database.Migrate();

        var rolYon = sp.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var r in new[] { "Admin", "Veteriner", "Uye" })
        {
            if (!await rolYon.RoleExistsAsync(r))
            {
                await rolYon.CreateAsync(new IdentityRole(r));
            }
        }

        var uyeYon = sp.GetRequiredService<UserManager<IdentityUser>>();
        if (await uyeYon.FindByEmailAsync(adminMail) == null)
        {
            var yonetici = new IdentityUser { UserName = adminMail, Email = adminMail };
            await uyeYon.CreateAsync(yonetici, "sau");
            await uyeYon.AddToRoleAsync(yonetici, "Admin");
        }

        // e-postasi olan her hekimin "Veteriner" rolunde hesabi olsun (sifre: vet)
        var vt = sp.GetRequiredService<KlinikContext>();
        foreach (var hekim in vt.Veterinerler.Where(v => v.Eposta != null).ToList())
        {
            if (await uyeYon.FindByEmailAsync(hekim.Eposta!) == null)
            {
                var hesap = new IdentityUser { UserName = hekim.Eposta, Email = hekim.Eposta };
                await uyeYon.CreateAsync(hesap, "vet");
                await uyeYon.AddToRoleAsync(hesap, "Veteriner");
            }
        }
    }
}
