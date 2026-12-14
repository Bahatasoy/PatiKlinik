using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace PatiKlinik.Data;

// site her acildiginda calisir: veritabani, roller ve admin hesabi hazir mi bakar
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
    }
}
