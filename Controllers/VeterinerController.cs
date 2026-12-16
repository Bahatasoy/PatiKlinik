using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PatiKlinik.Data;
using PatiKlinik.Models;

namespace PatiKlinik.Controllers;

public class VeterinerController : Controller
{
    private readonly KlinikContext _vt;

    public VeterinerController(KlinikContext vt)
    {
        _vt = vt;
    }

    public IActionResult Index()
    {
        // Include: hekimin hizmetlerini de birlikte getir
        var doktorlar = _vt.Veterinerler.Include(d => d.Hizmetler).ToList();
        return View(doktorlar);
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Ekle()
    {
        ViewBag.Hizmetler = _vt.Hizmetler.ToList();
        return View(new Veteriner { BaslamaSaati = 9, BitisSaati = 17 });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public IActionResult Ekle([Bind("AdSoyad,Uzmanlik,BaslamaSaati,BitisSaati")] Veteriner doktor, List<int> secilenler)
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
            ViewBag.Hizmetler = _vt.Hizmetler.ToList();
            return View(doktor);
        }

        // secilen kutucuklarin id'lerinden hizmetleri bul
        doktor.Hizmetler = _vt.Hizmetler.Where(x => secilenler.Contains(x.Id)).ToList();
        _vt.Veterinerler.Add(doktor);
        _vt.SaveChanges();
        TempData["Mesaj"] = doktor.AdSoyad + " eklendi.";
        return RedirectToAction("Index");
    }
}
