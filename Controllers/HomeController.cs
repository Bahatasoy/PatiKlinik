using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PatiKlinik.Models;

namespace PatiKlinik.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        // klinik pazar haric her gun 09:00 - 19:00 arasi acik
        var suAn = DateTime.Now;
        ViewBag.Acik = suAn.DayOfWeek != DayOfWeek.Sunday && suAn.Hour >= 9 && suAn.Hour < 19;
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
