using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PatiKlinik.Models;

namespace PatiKlinik.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        // klinik pazar haric her gun 09:00 - 19:00 arasi acik
        var simdi = DateTime.Now;
        ViewBag.Acik = simdi.DayOfWeek != DayOfWeek.Sunday && simdi.Hour >= 9 && simdi.Hour < 19;
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
