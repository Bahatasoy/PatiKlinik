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

    // ekleme ve duzenleme ayni form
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
    public IActionResult Ekle([Bind("Id,AdSoyad,Uzmanlik,BaslamaSaati,BitisSaati")] Veteriner doktor, List<int> secilenler)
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

        // duzenlemede eski kaydi hizmetleriyle birlikte cekiyoruz, e-postasi da kaybolmasin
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
        kayit.Hizmetler = _vt.Hizmetler.Where(x => secilenler.Contains(x.Id)).ToList();

        if (kayit.Id == 0)
        {
            _vt.Veterinerler.Add(kayit);
        }
        _vt.SaveChanges();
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

        // randevusu olan hekim silinirse randevulari da gider, izin vermiyoruz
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
