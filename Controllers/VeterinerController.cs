using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PatiKlinik.Data;

namespace PatiKlinik.Controllers;

public class VeterinerController : Controller
{
    private readonly KlinikContext _db;

    public VeterinerController(KlinikContext db)
    {
        _db = db;
    }

    public IActionResult Index()
    {
        // Include: hekimin hizmetlerini de birlikte getir
        var veterinerler = _db.Veterinerler.Include(v => v.Hizmetler).ToList();
        return View(veterinerler);
    }
}
