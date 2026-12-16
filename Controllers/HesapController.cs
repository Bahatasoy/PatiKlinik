using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PatiKlinik.Models;

namespace PatiKlinik.Controllers;

public class HesapController : Controller
{
    private readonly UserManager<IdentityUser> _uyeYon;
    private readonly SignInManager<IdentityUser> _oturum;

    public HesapController(UserManager<IdentityUser> uyeYon, SignInManager<IdentityUser> oturum)
    {
        _uyeYon = uyeYon;
        _oturum = oturum;
    }

    public IActionResult Giris()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Giris(HesapGirdisi frm, string? returnUrl)
    {
        if (!ModelState.IsValid)
        {
            return View(frm);
        }

        var cvp = await _oturum.PasswordSignInAsync(frm.Eposta, frm.Sifre, false, false);
        if (!cvp.Succeeded)
        {
            ModelState.AddModelError("", "E-posta ya da şifre yanlış");
            return View(frm);
        }

        // giris sayfasina bir sayfadan atildiysa oraya geri don (sadece kendi sitemizin adresi)
        if (Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl!);
        }
        return RedirectToAction("Index", "Home");
    }

    public IActionResult Kayit()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Kayit(HesapGirdisi frm)
    {
        if (!ModelState.IsValid)
        {
            return View(frm);
        }

        var yeniUye = new IdentityUser { UserName = frm.Eposta, Email = frm.Eposta };
        var cvp = await _uyeYon.CreateAsync(yeniUye, frm.Sifre);
        if (!cvp.Succeeded)
        {
            ModelState.AddModelError("", "Bu e-posta ile kayıt olunamadı (daha önce alınmış olabilir)");
            return View(frm);
        }

        // kendi kaydolan herkes "Uye" olur
        await _uyeYon.AddToRoleAsync(yeniUye, "Uye");
        await _oturum.SignInAsync(yeniUye, false);
        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cikis()
    {
        await _oturum.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    public IActionResult Yetkisiz()
    {
        return View();
    }
}
