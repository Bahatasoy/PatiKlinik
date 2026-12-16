using Microsoft.EntityFrameworkCore;
using PatiKlinik.Data;
using PatiKlinik.Models;

namespace PatiKlinik.Services;

// randevu kurallari sadece burada yazili.
// MVC sayfalari, API ve MCP hepsi bu sinifi kullaniyor
public class RandevuServisi
{
    private readonly KlinikContext _vt;

    public RandevuServisi(KlinikContext vt)
    {
        _vt = vt;
    }

    // bu saate randevu verilebilir mi? sorun varsa sebebini yazar, yoksa null doner
    private string? Sorun(Veteriner dr, Hizmet hz, DateTime bas)
    {
        var bit = bas.AddMinutes(hz.SureDakika);

        if (!dr.Hizmetler.Any(x => x.Id == hz.Id))
            return dr.AdSoyad + " bu hizmeti vermiyor.";
        if (bas.DayOfWeek == DayOfWeek.Sunday)
            return "Pazar günü klinik kapalı.";
        if (bas <= DateTime.Now)
            return "Geçmiş bir saate randevu alınamaz.";
        if (bas.Hour < dr.BaslamaSaati || bit > bas.Date.AddHours(dr.BitisSaati))
            return dr.AdSoyad + " sadece " + dr.BaslamaSaati + ":00 - " + dr.BitisSaati + ":00 arası çalışıyor.";

        // hekimin o gunku randevulari (reddedilenler yer kaplamaz)
        var oGun = _vt.Randevular
            .Where(r => r.VeterinerId == dr.Id && r.Durum != "Reddedildi"
                     && r.Tarih >= bas.Date && r.Tarih < bas.Date.AddDays(1))
            .ToList();

        // iki zaman araligi ust uste biniyor mu: biri bitmeden digeri basliyorsa cakisir
        bool cakisiyor = oGun.Any(r => bas < r.Tarih.AddMinutes(r.SureDakika) && r.Tarih < bit);
        if (cakisiyor)
            return "Bu saatte hekimin başka bir randevusu var.";

        return null;
    }

    // hekimin o gun o hizmet icin bos saatleri (yarim saatte bir bakar)
    public List<DateTime> BosSaatler(int veterinerId, int hizmetId, DateTime gun)
    {
        var uygunlar = new List<DateTime>();
        var dr = _vt.Veterinerler.Include(x => x.Hizmetler).FirstOrDefault(x => x.Id == veterinerId);
        var hz = _vt.Hizmetler.Find(hizmetId);
        if (dr == null || hz == null)
            return uygunlar;

        for (int dk = dr.BaslamaSaati * 60; dk < dr.BitisSaati * 60; dk += 30)
        {
            var aday = gun.Date.AddMinutes(dk);
            if (Sorun(dr, hz, aday) == null)
                uygunlar.Add(aday);
        }
        return uygunlar;
    }

    // "Bekliyor" durumunda randevu acar. olmazsa Hata dolu, olursa Kayit dolu doner
    public (string? Hata, Randevu? Kayit) Olustur(int hayvanId, int veterinerId, int hizmetId, DateTime bas, string sahipId)
    {
        var pati = _vt.EvcilHayvanlar.FirstOrDefault(p => p.Id == hayvanId && p.SahipId == sahipId);
        var dr = _vt.Veterinerler.Include(x => x.Hizmetler).FirstOrDefault(x => x.Id == veterinerId);
        var hz = _vt.Hizmetler.Find(hizmetId);
        if (pati == null) return ("Hayvan bulunamadı.", null);
        if (dr == null) return ("Hekim bulunamadı.", null);
        if (hz == null) return ("Hizmet bulunamadı.", null);

        var sorun = Sorun(dr, hz, bas);
        if (sorun != null)
            return (sorun, null);

        var yeni = new Randevu
        {
            EvcilHayvanId = pati.Id,
            VeterinerId = dr.Id,
            HizmetId = hz.Id,
            Tarih = bas,
            SureDakika = hz.SureDakika,
            Ucret = hz.Ucret,
            Durum = "Bekliyor"
        };
        _vt.Randevular.Add(yeni);
        _vt.SaveChanges();
        return (null, yeni);
    }
}
