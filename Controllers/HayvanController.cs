using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PatiKlinik.Data;
using PatiKlinik.Models;

namespace PatiKlinik.Controllers;

// her sorguda "bu hayvan giris yapan kisinin mi" diye bakiyoruz.
// boylece adres cubugunda id degistiren baskasinin hayvanini goremez
[Authorize]
public class HayvanController : Controller
{
    private readonly KlinikContext _db;

    public HayvanController(KlinikContext db)
    {
        _db = db;
    }

    // giris yapan kullanicinin id'si
    private string BenimId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public IActionResult Index()
    {
        var hayvanlar = _db.EvcilHayvanlar.Where(h => h.SahipId == BenimId).ToList();
        return View(hayvanlar);
    }

    public IActionResult Ekle(int? id)
    {
        if (id == null)
        {
            return View(new EvcilHayvan());
        }

        var hayvan = _db.EvcilHayvanlar.FirstOrDefault(h => h.Id == id && h.SahipId == BenimId);
        if (hayvan == null)
        {
            return NotFound();
        }
        return View(hayvan);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Ekle(EvcilHayvan hayvan)
    {
        if (hayvan.DogumTarihi > DateTime.Today)
        {
            ModelState.AddModelError("DogumTarihi", "Doğum tarihi ileri bir tarih olamaz");
        }
        if (!ModelState.IsValid)
        {
            return View(hayvan);
        }

        hayvan.SahipId = BenimId;
        if (hayvan.Id == 0)
        {
            _db.EvcilHayvanlar.Add(hayvan);
        }
        else
        {
            // baskasinin hayvanini duzenlemeye calisiyorsa durdur
            if (!_db.EvcilHayvanlar.Any(h => h.Id == hayvan.Id && h.SahipId == BenimId))
            {
                return NotFound();
            }
            _db.EvcilHayvanlar.Update(hayvan);
        }
        _db.SaveChanges();
        TempData["Mesaj"] = hayvan.Ad + " kaydedildi.";
        return RedirectToAction("Index");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Sil(int id)
    {
        var hayvan = _db.EvcilHayvanlar.FirstOrDefault(h => h.Id == id && h.SahipId == BenimId);
        if (hayvan == null)
        {
            return NotFound();
        }

        _db.EvcilHayvanlar.Remove(hayvan);
        _db.SaveChanges();
        TempData["Mesaj"] = hayvan.Ad + " silindi.";
        return RedirectToAction("Index");
    }
}
