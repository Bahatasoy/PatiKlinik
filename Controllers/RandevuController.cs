using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PatiKlinik.Data;
using PatiKlinik.Models;
using PatiKlinik.Services;

namespace PatiKlinik.Controllers;

[Authorize]
public class RandevuController : Controller
{
    private readonly KlinikContext _vt;
    private readonly RandevuServisi _servis;

    public RandevuController(KlinikContext vt, RandevuServisi servis)
    {
        _vt = vt;
        _servis = servis;
    }

    private string Kimim => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    // 1. adim: hizmet, hekim, gun secilir. ucu de secilince bos saatler gosterilir
    public IActionResult Al(int? hizmetId, int? veterinerId, DateTime? gun)
    {
        ViewBag.Hizmetler = _vt.Hizmetler.OrderBy(h => h.Ad).ToList();
        ViewBag.Hekimler = _vt.Veterinerler.Include(d => d.Hizmetler).ToList();
        ViewBag.Hayvanlarim = _vt.EvcilHayvanlar.Where(p => p.SahipId == Kimim).ToList();

        ViewBag.HizmetId = hizmetId;
        ViewBag.VeterinerId = veterinerId;
        ViewBag.Gun = gun ?? DateTime.Today.AddDays(1);

        if (hizmetId != null && veterinerId != null && gun != null)
        {
            ViewBag.Saatler = _servis.BosSaatler(veterinerId.Value, hizmetId.Value, gun.Value);
        }
        return View();
    }

    // 2. adim: saat fisine basinca buraya gelir
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Al(int hayvanId, int veterinerId, int hizmetId, DateTime baslangic)
    {
        var sonuc = _servis.Olustur(hayvanId, veterinerId, hizmetId, baslangic, Kimim);
        if (sonuc.Hata != null)
        {
            TempData["Hata"] = sonuc.Hata;
            return RedirectToAction("Al", new { hizmetId, veterinerId, gun = baslangic.ToString("yyyy-MM-dd") });
        }

        TempData["Mesaj"] = "Randevu talebin alındı. Onaylanınca durumu burada değişecek.";
        return RedirectToAction("Index");
    }

    public IActionResult Index()
    {
        var benimkiler = _vt.Randevular
            .Include(r => r.EvcilHayvan)
            .Include(r => r.Veteriner)
            .Include(r => r.Hizmet)
            .Where(r => r.EvcilHayvan!.SahipId == Kimim)
            .OrderByDescending(r => r.Tarih)
            .ToList();
        return View(benimkiler);
    }

    // uye kendi randevusunu iptal eder. tamamlanan muayene gecmisi silinmez
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Iptal(int id)
    {
        var rdv = _vt.Randevular.FirstOrDefault(r => r.Id == id && r.EvcilHayvan!.SahipId == Kimim);
        if (rdv == null)
        {
            return NotFound();
        }
        if (rdv.Durum == "Tamamlandi")
        {
            TempData["Mesaj"] = "Tamamlanan randevu iptal edilemez.";
            return RedirectToAction("Index");
        }

        _vt.Randevular.Remove(rdv);
        _vt.SaveChanges();
        TempData["Mesaj"] = "Randevu iptal edildi.";
        return RedirectToAction("Index");
    }

    // ---- admin ve hekim tarafi ----

    // admin hepsini gorur, hekim sadece kendisine gelenleri
    private IQueryable<Randevu> GelenSorgu()
    {
        var sorgu = _vt.Randevular
            .Include(r => r.EvcilHayvan)
            .Include(r => r.Veteriner)
            .Include(r => r.Hizmet)
            .AsQueryable();

        if (!User.IsInRole("Admin"))
        {
            sorgu = sorgu.Where(r => r.Veteriner!.Eposta == User.Identity!.Name);
        }
        return sorgu;
    }

    [Authorize(Roles = "Admin,Veteriner")]
    public IActionResult Gelenler()
    {
        // once bekleyenler, sonra tarihe gore
        var defter = GelenSorgu().OrderBy(r => r.Durum != "Bekliyor").ThenBy(r => r.Tarih).ToList();
        return View(defter);
    }

    // karar: "Onaylandi" ya da "Reddedildi". sadece bekleyen randevuya muhur basilir
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Veteriner")]
    public IActionResult Muhurle(int id, string karar)
    {
        var rdv = GelenSorgu().FirstOrDefault(r => r.Id == id);
        if (rdv == null)
        {
            return NotFound();
        }
        if (rdv.Durum == "Bekliyor" && (karar == "Onaylandi" || karar == "Reddedildi"))
        {
            rdv.Durum = karar;
            _vt.SaveChanges();
        }
        return RedirectToAction("Gelenler");
    }

    // onaylanan randevu muayeneden sonra notla kapatilir
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Veteriner")]
    public IActionResult Tamamla(int id, string muayeneNotu)
    {
        var rdv = GelenSorgu().FirstOrDefault(r => r.Id == id);
        if (rdv == null)
        {
            return NotFound();
        }
        if (rdv.Durum == "Onaylandi" && !string.IsNullOrWhiteSpace(muayeneNotu))
        {
            rdv.MuayeneNotu = muayeneNotu.Trim();
            rdv.Durum = "Tamamlandi";
            _vt.SaveChanges();
        }
        return RedirectToAction("Gelenler");
    }
}
