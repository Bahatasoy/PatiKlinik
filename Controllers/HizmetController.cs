using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PatiKlinik.Data;
using PatiKlinik.Models;

namespace PatiKlinik.Controllers;

public class HizmetController : Controller
{
    private readonly KlinikContext _vt;

    public HizmetController(KlinikContext vt)
    {
        _vt = vt;
    }

    public IActionResult Index()
    {
        var liste = _vt.Hizmetler.OrderBy(h => h.Ad).ToList();
        return View(liste);
    }

    // ekleme ve duzenleme ayni form: id yoksa yeni, varsa duzenle
    [Authorize(Roles = "Admin")]
    public IActionResult Ekle(int? id)
    {
        if (id == null)
        {
            return View(new Hizmet());
        }

        var hz = _vt.Hizmetler.Find(id);
        if (hz == null)
        {
            return NotFound();
        }
        return View(hz);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public IActionResult Ekle([Bind("Id,Ad,SureDakika,Ucret")] Hizmet hz)
    {
        if (!ModelState.IsValid)
        {
            return View(hz);
        }

        if (hz.Id == 0)
        {
            _vt.Hizmetler.Add(hz);
        }
        else
        {
            _vt.Hizmetler.Update(hz);
        }
        _vt.SaveChanges();
        TempData["Mesaj"] = hz.Ad + " kaydedildi.";
        return RedirectToAction("Index");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public IActionResult Sil(int id)
    {
        var hz = _vt.Hizmetler.Find(id);
        if (hz == null)
        {
            return NotFound();
        }
        if (_vt.Randevular.Any(r => r.HizmetId == id))
        {
            TempData["Hata"] = hz.Ad + " silinemez, bu hizmetle alınmış randevular var.";
            return RedirectToAction("Index");
        }

        _vt.Hizmetler.Remove(hz);
        _vt.SaveChanges();
        TempData["Mesaj"] = hz.Ad + " silindi.";
        return RedirectToAction("Index");
    }
}
