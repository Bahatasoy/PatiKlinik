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

    public IActionResult Ekle()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Ekle(Hizmet hizmet)
    {
        if (!ModelState.IsValid)
        {
            return View(hizmet);
        }

        _db.Hizmetler.Add(hizmet);
        _db.SaveChanges();
        TempData["Mesaj"] = hizmet.Ad + " eklendi.";
        return RedirectToAction("Index");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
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
