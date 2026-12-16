using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PatiKlinik.Data;
using PatiKlinik.Models;

namespace PatiKlinik.Controllers;

[Authorize]
public class AsiController : Controller
{
    private readonly KlinikContext _vt;

    public AsiController(KlinikContext vt)
    {
        _vt = vt;
    }

    private string Kimim => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    // id = hayvanin id'si. hayvan baskasinin ise karne acilmaz
    // duzenle = duzenlenecek asinin id'si, alttaki form onunla dolar
    public IActionResult Karne(int id, int? duzenle)
    {
        var karneSahibi = _vt.EvcilHayvanlar
            .Include(e => e.Asilar)
            .FirstOrDefault(e => e.Id == id && e.SahipId == Kimim);

        if (karneSahibi == null)
        {
            return NotFound();
        }
        ViewBag.Duzenlenen = karneSahibi.Asilar.FirstOrDefault(a => a.Id == duzenle);
        return View(karneSahibi);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Ekle([Bind("Id,AsiAdi,YapildigiTarih,SonrakiDozTarihi,EvcilHayvanId")] AsiKaydi yeni)
    {
        // once hayvan gercekten bu kullanicinin mi
        bool benimMi = _vt.EvcilHayvanlar.Any(e => e.Id == yeni.EvcilHayvanId && e.SahipId == Kimim);
        // duzenlemede kayit da bu kullanicinin olmali
        if (yeni.Id != 0 && !_vt.AsiKayitlari.Any(a => a.Id == yeni.Id && a.EvcilHayvan!.SahipId == Kimim))
        {
            benimMi = false;
        }
        if (!benimMi)
        {
            return NotFound();
        }

        if (yeni.YapildigiTarih > DateTime.Today)
        {
            TempData["Hata"] = "Aşı ileri bir tarihte yapılmış olamaz.";
        }
        else if (yeni.SonrakiDozTarihi != null && yeni.SonrakiDozTarihi <= yeni.YapildigiTarih)
        {
            TempData["Hata"] = "Sonraki doz, aşı tarihinden sonra olmalı.";
        }
        else if (!ModelState.IsValid)
        {
            TempData["Hata"] = "Aşı adını yazın.";
        }
        else
        {
            if (yeni.Id == 0)
            {
                _vt.AsiKayitlari.Add(yeni);
            }
            else
            {
                _vt.AsiKayitlari.Update(yeni);
            }
            _vt.SaveChanges();
            TempData["Mesaj"] = yeni.AsiAdi + " karneye işlendi.";
        }
        return RedirectToAction("Karne", new { id = yeni.EvcilHayvanId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Sil(int id)
    {
        // asinin bagli oldugu hayvanin sahibine bakiyoruz
        var silinecek = _vt.AsiKayitlari.FirstOrDefault(a => a.Id == id && a.EvcilHayvan!.SahipId == Kimim);
        if (silinecek == null)
        {
            return NotFound();
        }

        _vt.AsiKayitlari.Remove(silinecek);
        _vt.SaveChanges();
        TempData["Mesaj"] = silinecek.AsiAdi + " karneden silindi.";
        return RedirectToAction("Karne", new { id = silinecek.EvcilHayvanId });
    }
}
