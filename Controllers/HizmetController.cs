using Microsoft.AspNetCore.Mvc;
using PatiKlinik.Data;

namespace PatiKlinik.Controllers;

public class HizmetController : Controller
{
    private readonly KlinikContext _db;

    public HizmetController(KlinikContext db)
    {
        _db = db;
    }

    public IActionResult Index()
    {
        var hizmetler = _db.Hizmetler.OrderBy(h => h.Ad).ToList();
        return View(hizmetler);
    }
}
