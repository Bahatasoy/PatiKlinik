using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace PatiKlinik.Data;

// site her acildiginda calisir: veritabani, roller ve admin hesabi hazir mi bakar
public static class Hazirlik
{
    public static async Task Calistir(IServiceProvider servisler, string adminEposta)
    {
        // veritabani yoksa migration'larla olusturur
        servisler.GetRequiredService<KlinikContext>().Database.Migrate();

        var roller = servisler.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var rol in new[] { "Admin", "Veteriner", "Uye" })
        {
            if (!await roller.RoleExistsAsync(rol))
            {
                await roller.CreateAsync(new IdentityRole(rol));
            }
        }

        var kullanicilar = servisler.GetRequiredService<UserManager<IdentityUser>>();
        if (await kullanicilar.FindByEmailAsync(adminEposta) == null)
        {
            var admin = new IdentityUser { UserName = adminEposta, Email = adminEposta };
            await kullanicilar.CreateAsync(admin, "sau");
            await kullanicilar.AddToRoleAsync(admin, "Admin");
        }
    }
}
