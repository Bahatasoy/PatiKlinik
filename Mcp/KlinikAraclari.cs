using System.ComponentModel;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using ModelContextProtocol.Server;
using PatiKlinik.Data;
using PatiKlinik.Services;

namespace PatiKlinik.Mcp;

// MCP istemcisinin (ornek: MCP Inspector, Claude) cagirabildigi 3 arac.
// /mcp adresi giris istiyor, araclar sadece giris yapan kisinin hayvanlarina bakar.
// randevu kurallari yine RandevuServisi'nde, burada tekrar yazilmadi.
[McpServerToolType]
public static class KlinikAraclari
{
    private static string Kimim(IHttpContextAccessor erisim) =>
        erisim.HttpContext!.User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [McpServerTool(Name = "uygun_saatler", ReadOnly = true)]
    [Description("Bir hizmet için verilen gündeki boş randevu saatlerini hekim hekim listeler.")]
    public static string UygunSaatler(KlinikContext vt, RandevuServisi servis,
        [Description("Hizmet adı, örnek: Muayene, Aşı, Kısırlaştırma")] string hizmetAdi,
        [Description("Gün, örnek: 2026-12-21")] string tarih)
    {
        if (!DateTime.TryParse(tarih, out var gun))
            return "Tarihi 2026-12-21 şeklinde yaz.";

        var hz = vt.Hizmetler.AsEnumerable()
            .FirstOrDefault(h => string.Equals(h.Ad, hizmetAdi, StringComparison.OrdinalIgnoreCase));
        if (hz == null)
            return "Böyle bir hizmet yok. Hizmetler: " + string.Join(", ", vt.Hizmetler.Select(h => h.Ad));

        var cevap = hz.Ad + " (" + hz.SureDakika + " dk, " + hz.Ucret + " TL) - " + gun.ToString("dd.MM.yyyy") + "\n";
        foreach (var dr in vt.Veterinerler.Where(d => d.Hizmetler.Any(h => h.Id == hz.Id)).ToList())
        {
            var saatler = servis.BosSaatler(dr.Id, hz.Id, gun).Select(s => s.ToString("HH:mm")).ToList();
            cevap += "- " + dr.AdSoyad + " (hekimId " + dr.Id + "): "
                   + (saatler.Count == 0 ? "boş saat yok" : string.Join(", ", saatler)) + "\n";
        }
        return cevap;
    }

    [McpServerTool(Name = "asi_takvimi", ReadOnly = true)]
    [Description("Giriş yapan kullanıcının hayvanının geçmiş ve yaklaşan aşılarını gösterir.")]
    public static string AsiTakvimi(KlinikContext vt, IHttpContextAccessor erisim,
        [Description("Hayvanın adı, örnek: Boncuk")] string hayvanAdi)
    {
        var benimkiler = vt.EvcilHayvanlar.Include(e => e.Asilar).Where(e => e.SahipId == Kimim(erisim)).ToList();
        var pati = benimkiler.FirstOrDefault(e => string.Equals(e.Ad, hayvanAdi, StringComparison.OrdinalIgnoreCase));
        if (pati == null)
            return "Bu isimde hayvanın yok. Hayvanların: " + string.Join(", ", benimkiler.Select(e => e.Ad));

        if (pati.Asilar.Count == 0)
            return pati.Ad + " için kayıtlı aşı yok.";

        var cevap = pati.Ad + " aşı takvimi:\n";
        foreach (var a in pati.Asilar.OrderBy(a => a.YapildigiTarih))
        {
            cevap += "- " + a.AsiAdi + ": yapıldı " + a.YapildigiTarih.ToString("dd.MM.yyyy");
            if (a.SonrakiDozTarihi != null)
            {
                cevap += ", sonraki doz " + a.SonrakiDozTarihi.Value.ToString("dd.MM.yyyy")
                       + (a.SonrakiDozTarihi < DateTime.Today ? " (GECİKTİ)" : " (yaklaşan)");
            }
            cevap += "\n";
        }
        return cevap;
    }

    [McpServerTool(Name = "randevu_olustur", Destructive = false)]
    [Description("Giriş yapan kullanıcının hayvanı için 'Bekliyor' durumunda randevu açar. Olmazsa sebebini söyler.")]
    public static string RandevuOlustur(KlinikContext vt, RandevuServisi servis, IHttpContextAccessor erisim,
        [Description("Hayvanın adı, örnek: Boncuk")] string hayvanAdi,
        [Description("Hizmet adı, örnek: Muayene")] string hizmetAdi,
        [Description("Hekim numarası (uygun_saatler aracındaki hekimId)")] int hekimId,
        [Description("Başlangıç, örnek: 2026-12-21 10:30")] string baslangic)
    {
        string kimim = Kimim(erisim);
        var pati = vt.EvcilHayvanlar.Where(e => e.SahipId == kimim).AsEnumerable()
            .FirstOrDefault(e => string.Equals(e.Ad, hayvanAdi, StringComparison.OrdinalIgnoreCase));
        var hz = vt.Hizmetler.AsEnumerable()
            .FirstOrDefault(h => string.Equals(h.Ad, hizmetAdi, StringComparison.OrdinalIgnoreCase));

        if (pati == null) return "Olmadı: bu isimde hayvanın yok.";
        if (hz == null) return "Olmadı: böyle bir hizmet yok.";
        if (!DateTime.TryParse(baslangic, out var bas)) return "Olmadı: saati 2026-12-21 10:30 şeklinde yaz.";

        var sonuc = servis.Olustur(pati.Id, hekimId, hz.Id, bas, kimim);
        if (sonuc.Hata != null)
            return "Olmadı: " + sonuc.Hata;

        return "Randevu açıldı (no " + sonuc.Kayit!.Id + "): " + pati.Ad + ", " + hz.Ad + ", "
             + bas.ToString("dd.MM.yyyy HH:mm") + ". Durum: Bekliyor, hekim onaylayınca kesinleşir.";
    }
}
