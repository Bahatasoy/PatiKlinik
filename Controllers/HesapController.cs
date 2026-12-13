using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PatiKlinik.Models;

namespace PatiKlinik.Controllers;

public class HesapController : Controller
{
    private readonly UserManager<IdentityUser> _kullanicilar;
    private readonly SignInManager<IdentityUser> _giris;

    public HesapController(UserManager<IdentityUser> kullanicilar, SignInManager<IdentityUser> giris)
    {
        _kullanicilar = kullanicilar;
        _giris = giris;
    }

    public IActionResult Giris()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Giris(HesapGirdisi girdi)
    {
        if (!ModelState.IsValid)
        {
            return View(girdi);
        }

        var sonuc = await _giris.PasswordSignInAsync(girdi.Eposta, girdi.Sifre, false, false);
        if (!sonuc.Succeeded)
        {
            ModelState.AddModelError("", "E-posta ya da şifre yanlış");
            return View(girdi);
        }
        return RedirectToAction("Index", "Home");
    }

    public IActionResult Kayit()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Kayit(HesapGirdisi girdi)
    {
        if (!ModelState.IsValid)
        {
            return View(girdi);
        }

        var kullanici = new IdentityUser { UserName = girdi.Eposta, Email = girdi.Eposta };
        var sonuc = await _kullanicilar.CreateAsync(kullanici, girdi.Sifre);
        if (!sonuc.Succeeded)
        {
            ModelState.AddModelError("", "Bu e-posta ile kayıt olunamadı (daha önce alınmış olabilir)");
            return View(girdi);
        }

        // kendi kaydolan herkes "Uye" olur
        await _kullanicilar.AddToRoleAsync(kullanici, "Uye");
        await _giris.SignInAsync(kullanici, false);
        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cikis()
    {
        await _giris.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    public IActionResult Yetkisiz()
    {
        return View();
    }
}
