using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PatiKlinik.Data;

namespace PatiKlinik.Controllers;

[Authorize(Roles = "Admin")]
public class YonetimController : Controller
{
    private readonly KlinikContext _vt;

    public YonetimController(KlinikContext vt)
    {
        _vt = vt;
    }

    public IActionResult Index()
    {
        var bugun = DateTime.Today;
        ViewBag.Hesap = _vt.Users.Count();
        ViewBag.Hayvan = _vt.EvcilHayvanlar.Count();
        ViewBag.Bekleyen = _vt.Randevular.Count(r => r.Durum == "Bekliyor");
        ViewBag.Bugun = _vt.Randevular.Count(r => r.Tarih >= bugun && r.Tarih < bugun.AddDays(1) && r.Durum != "Reddedildi");
        ViewBag.Ciro = _vt.Randevular.Where(r => r.Durum == "Tamamlandi").Sum(r => r.Ucret);
        return View();
    }
}
