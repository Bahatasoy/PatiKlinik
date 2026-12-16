using System.Text;
using Microsoft.AspNetCore.Identity;

namespace PatiKlinik.Services;

// API ve MCP tarayicidan cagrilmadigi icin cerez yok.
// istemci her istekte "Authorization: Basic base64(eposta:sifre)" basligini gonderir,
// biz de sitedeki kullanici gibi giris yapmis sayariz.
public static class BasicGiris
{
    public static async Task Kontrol(HttpContext ctx, Func<Task> devam)
    {
        string baslik = ctx.Request.Headers.Authorization.ToString();
        if (baslik.StartsWith("Basic "))
        {
            try
            {
                var parca = Encoding.UTF8.GetString(Convert.FromBase64String(baslik.Substring(6))).Split(':', 2);
                var uyeYon = ctx.RequestServices.GetRequiredService<UserManager<IdentityUser>>();
                var uye = parca.Length == 2 ? await uyeYon.FindByEmailAsync(parca[0]) : null;

                if (uye != null && await uyeYon.CheckPasswordAsync(uye, parca[1]))
                {
                    var oturum = ctx.RequestServices.GetRequiredService<SignInManager<IdentityUser>>();
                    ctx.User = await oturum.CreateUserPrincipalAsync(uye);
                }
            }
            catch (FormatException)
            {
                // bozuk baslik: giris yapmamis gibi devam et
            }
        }
        await devam();
    }
}
