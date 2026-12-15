using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PatiKlinik.Data;

namespace PatiKlinik.Controllers;

[Authorize]
public class AsiController : Controller
{
    private readonly KlinikContext _vt;

    public AsiController(KlinikContext vt)
    {
        _vt = vt;
    }

    private string Kimim => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    // id = hayvanin id'si. hayvan baskasinin ise karne acilmaz
    public IActionResult Karne(int id)
    {
        var karneSahibi = _vt.EvcilHayvanlar
            .Include(e => e.Asilar)
            .FirstOrDefault(e => e.Id == id && e.SahipId == Kimim);

        if (karneSahibi == null)
        {
            return NotFound();
        }
        return View(karneSahibi);
    }
}
