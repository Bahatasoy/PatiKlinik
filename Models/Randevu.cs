namespace PatiKlinik.Models;

public class Randevu
{
    public int Id { get; set; }
    public DateTime Tarih { get; set; }

    // hizmetin fiyati sonradan degisebilir, o yuzden randevu aninda kopyaliyoruz
    public int SureDakika { get; set; }
    public int Ucret { get; set; }

    // Bekliyor, Onaylandi, Reddedildi, Tamamlandi
    public string Durum { get; set; } = "Bekliyor";
    public string? MuayeneNotu { get; set; }

    public int EvcilHayvanId { get; set; }
    public EvcilHayvan? EvcilHayvan { get; set; }

    public int VeterinerId { get; set; }
    public Veteriner? Veteriner { get; set; }

    public int HizmetId { get; set; }
    public Hizmet? Hizmet { get; set; }
}
