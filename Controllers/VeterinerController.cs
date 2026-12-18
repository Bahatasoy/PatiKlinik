using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PatiKlinik.Data;
using PatiKlinik.Models;

namespace PatiKlinik.Controllers;

public class VeterinerController : Controller
{
    private readonly KlinikContext _vt;
    private readonly UserManager<IdentityUser> _uyeYon;

    public VeterinerController(KlinikContext vt, UserManager<IdentityUser> uyeYon)
    {
        _vt = vt;
        _uyeYon = uyeYon;
    }

    public IActionResult Index()
    {
        var doktorlar = _vt.Veterinerler.Include(d => d.Hizmetler).ToList();
        return View(doktorlar);
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Ekle(int? id)
    {
        var doktor = id == null
            ? new Veteriner { BaslamaSaati = 9, BitisSaati = 17 }
            : _vt.Veterinerler.Include(d => d.Hizmetler).FirstOrDefault(d => d.Id == id);
        if (doktor == null)
        {
            return NotFound();
        }

        ViewBag.Hizmetler = _vt.Hizmetler.ToList();
        return View(doktor);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Ekle([Bind("Id,AdSoyad,Uzmanlik,BaslamaSaati,BitisSaati,Eposta")] Veteriner doktor, List<int> secilenler)
    {
        if (doktor.BitisSaati <= doktor.BaslamaSaati)
        {
            ModelState.AddModelError("BitisSaati", "Bitiş saati başlamadan sonra olmalı");
        }
        if (secilenler.Count == 0)
        {
            ModelState.AddModelError("", "En az bir hizmet seçin");
        }

        if (!ModelState.IsValid)
        {
            doktor.Hizmetler = _vt.Hizmetler.Where(x => secilenler.Contains(x.Id)).ToList();
            ViewBag.Hizmetler = _vt.Hizmetler.ToList();
            return View(doktor);
        }

        var kayit = doktor.Id == 0
            ? new Veteriner()
            : _vt.Veterinerler.Include(d => d.Hizmetler).FirstOrDefault(d => d.Id == doktor.Id);
        if (kayit == null)
        {
            return NotFound();
        }

        kayit.AdSoyad = doktor.AdSoyad;
        kayit.Uzmanlik = doktor.Uzmanlik;
        kayit.BaslamaSaati = doktor.BaslamaSaati;
        kayit.BitisSaati = doktor.BitisSaati;
        kayit.Eposta = string.IsNullOrWhiteSpace(doktor.Eposta) ? null : doktor.Eposta.Trim();
        kayit.Hizmetler = _vt.Hizmetler.Where(x => secilenler.Contains(x.Id)).ToList();

        if (kayit.Id == 0)
        {
            _vt.Veterinerler.Add(kayit);
        }
        _vt.SaveChanges();

        if (kayit.Eposta != null && await _uyeYon.FindByEmailAsync(kayit.Eposta) == null)
        {
            var hesap = new IdentityUser { UserName = kayit.Eposta, Email = kayit.Eposta };
            var sonuc = await _uyeYon.CreateAsync(hesap, "vet");
            if (sonuc.Succeeded)
            {
                await _uyeYon.AddToRoleAsync(hesap, "Veteriner");
            }
        }

        TempData["Mesaj"] = kayit.AdSoyad + " kaydedildi.";
        return RedirectToAction("Index");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public IActionResult Sil(int id)
    {
        var doktor = _vt.Veterinerler.Find(id);
        if (doktor == null)
        {
            return NotFound();
        }

        if (_vt.Randevular.Any(r => r.VeterinerId == id))
        {
            TempData["Hata"] = doktor.AdSoyad + " silinemez, adına kayıtlı randevular var.";
            return RedirectToAction("Index");
        }

        _vt.Veterinerler.Remove(doktor);
        _vt.SaveChanges();
        TempData["Mesaj"] = doktor.AdSoyad + " silindi.";
        return RedirectToAction("Index");
    }
}
