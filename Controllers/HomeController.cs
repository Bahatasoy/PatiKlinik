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

        // alttaki kayan bantta hizmet adlari yazar
        ViewBag.Bant = _vt.Hizmetler.Select(h => h.Ad).ToList();
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
