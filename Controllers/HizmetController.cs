using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PatiKlinik.Data;
using PatiKlinik.Models;

namespace PatiKlinik.Controllers;

public class HizmetController : Controller
{
    private readonly KlinikContext _db;

    public HizmetController(KlinikContext db)
    {
        _db = db;
    }

    public IActionResult Index()
    {
        var hizmetler = _db.Hizmetler.OrderBy(h => h.Ad).ToList();
        return View(hizmetler);
    }

    // ekleme ve duzenleme ayni form: id yoksa yeni, varsa duzenle
    [Authorize(Roles = "Admin")]
    public IActionResult Ekle(int? id)
    {
        if (id == null)
        {
            return View(new Hizmet());
        }

        var hizmet = _db.Hizmetler.Find(id);
        if (hizmet == null)
        {
            return NotFound();
        }
        return View(hizmet);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public IActionResult Ekle(Hizmet hizmet)
    {
        if (!ModelState.IsValid)
        {
            return View(hizmet);
        }

        if (hizmet.Id == 0)
        {
            _db.Hizmetler.Add(hizmet);
        }
        else
        {
            _db.Hizmetler.Update(hizmet);
        }
        _db.SaveChanges();
        TempData["Mesaj"] = hizmet.Ad + " kaydedildi.";
        return RedirectToAction("Index");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public IActionResult Sil(int id)
    {
        var hizmet = _db.Hizmetler.Find(id);
        if (hizmet == null)
        {
            return NotFound();
        }

        _db.Hizmetler.Remove(hizmet);
        _db.SaveChanges();
        TempData["Mesaj"] = hizmet.Ad + " silindi.";
        return RedirectToAction("Index");
    }
}
