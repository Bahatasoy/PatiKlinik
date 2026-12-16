using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PatiKlinik.Data;
using PatiKlinik.Models;
using PatiKlinik.Services;

namespace PatiKlinik.Controllers;

[ApiController]
[Route("api")]
public class KlinikApiController : ControllerBase
{
    private readonly KlinikContext _vt;
    private readonly RandevuServisi _servis;

    public KlinikApiController(KlinikContext vt, RandevuServisi servis)
    {
        _vt = vt;
        _servis = servis;
    }

    // GET /api/hekimler  ya da  /api/hekimler?hizmetId=3  (o hizmeti verenler)
    [HttpGet("hekimler")]
    public ActionResult<List<HekimDto>> Hekimler(int? hizmetId)
    {
        var sorgu = _vt.Veterinerler.AsQueryable();
        if (hizmetId != null)
        {
            sorgu = sorgu.Where(d => d.Hizmetler.Any(h => h.Id == hizmetId));
        }

        var liste = sorgu
            .OrderBy(d => d.AdSoyad)
            .Select(d => new HekimDto(d.Id, d.AdSoyad, d.Uzmanlik,
                d.BaslamaSaati + ":00-" + d.BitisSaati + ":00",
                d.Hizmetler.Select(h => h.Ad).ToList()))
            .ToList();
        return Ok(liste);
    }

    // GET /api/hekimler/2
    [HttpGet("hekimler/{id}")]
    public ActionResult<HekimDto> Hekim(int id)
    {
        var bulunan = _vt.Veterinerler
            .Where(d => d.Id == id)
            .Select(d => new HekimDto(d.Id, d.AdSoyad, d.Uzmanlik,
                d.BaslamaSaati + ":00-" + d.BitisSaati + ":00",
                d.Hizmetler.Select(h => h.Ad).ToList()))
            .FirstOrDefault();

        if (bulunan == null)
        {
            return NotFound(new { hata = "Böyle bir hekim yok." });
        }
        return Ok(bulunan);
    }

    // GET /api/bos-saatler?hizmetId=1&veterinerId=1&gun=2026-12-21
    [HttpGet("bos-saatler")]
    public ActionResult<List<string>> BosSaatler(int hizmetId, int veterinerId, DateTime? gun)
    {
        if (gun == null)
        {
            return BadRequest(new { hata = "gun parametresi lazım, örnek: 2026-12-21" });
        }
        if (!_vt.Hizmetler.Any(h => h.Id == hizmetId) || !_vt.Veterinerler.Any(d => d.Id == veterinerId))
        {
            return NotFound(new { hata = "Hizmet ya da hekim bulunamadı." });
        }

        var saatler = _servis.BosSaatler(veterinerId, hizmetId, gun.Value)
            .Select(s => s.ToString("HH:mm"))
            .ToList();
        return Ok(saatler);
    }

    // GET /api/randevularim  (giris gerekli, sadece kendi randevularin)
    [Authorize]
    [HttpGet("randevularim")]
    public ActionResult<List<RandevuDto>> Randevularim()
    {
        string kimim = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var liste = _vt.Randevular
            .Where(r => r.EvcilHayvan!.SahipId == kimim)
            .OrderBy(r => r.Tarih)
            .Select(r => new RandevuDto(r.Id, r.EvcilHayvan!.Ad, r.Hizmet!.Ad, r.Veteriner!.AdSoyad,
                r.Tarih, r.SureDakika, r.Ucret, r.Durum))
            .ToList();
        return Ok(liste);
    }

    // POST /api/randevular  govde: { "hayvanId": 1, "veterinerId": 1, "hizmetId": 1, "baslangic": "2026-12-21T10:00" }
    [Authorize]
    [HttpPost("randevular")]
    public ActionResult<RandevuDto> RandevuAc(RandevuIstegi istek)
    {
        string kimim = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var sonuc = _servis.Olustur(istek.HayvanId, istek.VeterinerId, istek.HizmetId, istek.Baslangic, kimim);
        if (sonuc.Hata != null)
        {
            return BadRequest(new { hata = sonuc.Hata });
        }

        var r = _vt.Randevular.Include(x => x.EvcilHayvan).Include(x => x.Hizmet).Include(x => x.Veteriner)
            .First(x => x.Id == sonuc.Kayit!.Id);
        var dto = new RandevuDto(r.Id, r.EvcilHayvan!.Ad, r.Hizmet!.Ad, r.Veteriner!.AdSoyad, r.Tarih, r.SureDakika, r.Ucret, r.Durum);
        return StatusCode(201, dto);
    }

    // GET /api/rapor/hizmetler  hizmet turune gore randevu sayisi ve ciro (sadece admin)
    [Authorize(Roles = "Admin")]
    [HttpGet("rapor/hizmetler")]
    public ActionResult<List<HizmetRaporuDto>> HizmetRaporu()
    {
        var rapor = _vt.Randevular
            .Where(r => r.Durum != "Reddedildi")
            .GroupBy(r => r.Hizmet!.Ad)
            .OrderByDescending(g => g.Sum(r => r.Ucret))
            .Select(g => new HizmetRaporuDto(g.Key, g.Count(), g.Sum(r => r.Ucret)))
            .ToList();
        return Ok(rapor);
    }
}
