using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PatiKlinik.Data;
using PatiKlinik.Models;

namespace PatiKlinik.Controllers;

public class HomeController : Controller
{
    private readonly KlinikContext _vt;

    public HomeController(KlinikContext vt)
    {
        _vt = vt;
    }

    public IActionResult Index()
    {
        // klinik pazar haric her gun 09:00 - 19:00 arasi acik
        var suAn = DateTime.Now;
        ViewBag.Acik = suAn.DayOfWeek != DayOfWeek.Sunday && suAn.Hour >= 9 && suAn.Hour < 19;

        // fiyat listesi ve kayan bant icin hizmetler, alttaki tablo icin hekimler
        ViewBag.Hizmetler = _vt.Hizmetler.OrderBy(h => h.Ucret).ToList();
        ViewBag.Hekimler = _vt.Veterinerler.OrderBy(d => d.BaslamaSaati).ToList();
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
