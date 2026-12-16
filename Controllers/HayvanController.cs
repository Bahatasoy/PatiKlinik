using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PatiKlinik.Data;
using PatiKlinik.Models;

namespace PatiKlinik.Controllers;

// her sorguda "bu hayvan giris yapan kisinin mi" diye bakiyoruz.
// boylece adres cubugunda id degistiren baskasinin hayvanini goremez
[Authorize]
public class HayvanController : Controller
{
    private readonly KlinikContext _vt;

    public HayvanController(KlinikContext vt)
    {
        _vt = vt;
    }

    // giris yapan kullanicinin id'si
    private string Kimim => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public IActionResult Index()
    {
        var dosyalarim = _vt.EvcilHayvanlar.Include(p => p.Asilar).Where(p => p.SahipId == Kimim).ToList();
        return View(dosyalarim);
    }

    public IActionResult Ekle(int? id)
    {
        if (id == null)
        {
            return View(new EvcilHayvan());
        }

        var pati = _vt.EvcilHayvanlar.FirstOrDefault(p => p.Id == id && p.SahipId == Kimim);
        if (pati == null)
        {
            return NotFound();
        }
        return View(pati);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    // Bind: formdan sadece bu alanlar alinir, biri gizlice Asilar ya da SahipId gonderse bile dikkate alinmaz
    public IActionResult Ekle([Bind("Id,Ad,Tur,Irk,DogumTarihi,Kilo")] EvcilHayvan pati)
    {
        if (pati.DogumTarihi > DateTime.Today)
        {
            ModelState.AddModelError("DogumTarihi", "Doğum tarihi ileri bir tarih olamaz");
        }
        if (!ModelState.IsValid)
        {
            return View(pati);
        }

        pati.SahipId = Kimim;
        if (pati.Id == 0)
        {
            _vt.EvcilHayvanlar.Add(pati);
        }
        else
        {
            // baskasinin hayvanini duzenlemeye calisiyorsa durdur
            if (!_vt.EvcilHayvanlar.Any(p => p.Id == pati.Id && p.SahipId == Kimim))
            {
                return NotFound();
            }
            _vt.EvcilHayvanlar.Update(pati);
        }
        _vt.SaveChanges();
        TempData["Mesaj"] = pati.Ad + " kaydedildi.";
        return RedirectToAction("Index");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Sil(int id)
    {
        var pati = _vt.EvcilHayvanlar.FirstOrDefault(p => p.Id == id && p.SahipId == Kimim);
        if (pati == null)
        {
            return NotFound();
        }

        _vt.EvcilHayvanlar.Remove(pati);
        _vt.SaveChanges();
        TempData["Mesaj"] = pati.Ad + " silindi.";
        return RedirectToAction("Index");
    }
}
