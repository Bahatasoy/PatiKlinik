using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PatiKlinik.Data;
using PatiKlinik.Models;

namespace PatiKlinik.Controllers;

public class VeterinerController : Controller
{
    private readonly KlinikContext _db;

    public VeterinerController(KlinikContext db)
    {
        _db = db;
    }

    public IActionResult Index()
    {
        // Include: hekimin hizmetlerini de birlikte getir
        var veterinerler = _db.Veterinerler.Include(v => v.Hizmetler).ToList();
        return View(veterinerler);
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Ekle()
    {
        ViewBag.Hizmetler = _db.Hizmetler.ToList();
        return View(new Veteriner { BaslamaSaati = 9, BitisSaati = 17 });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public IActionResult Ekle(Veteriner veteriner, List<int> hizmetIdler)
    {
        if (veteriner.BitisSaati <= veteriner.BaslamaSaati)
        {
            ModelState.AddModelError("BitisSaati", "Bitiş saati başlamadan sonra olmalı");
        }
        if (hizmetIdler.Count == 0)
        {
            ModelState.AddModelError("", "En az bir hizmet seçin");
        }

        if (!ModelState.IsValid)
        {
            ViewBag.Hizmetler = _db.Hizmetler.ToList();
            return View(veteriner);
        }

        // secilen kutucuklarin id'lerinden hizmetleri bul
        veteriner.Hizmetler = _db.Hizmetler.Where(h => hizmetIdler.Contains(h.Id)).ToList();
        _db.Veterinerler.Add(veteriner);
        _db.SaveChanges();
        TempData["Mesaj"] = veteriner.AdSoyad + " eklendi.";
        return RedirectToAction("Index");
    }
}
