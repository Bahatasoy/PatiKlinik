namespace PatiKlinik.Models;

public class AsiKaydi
{
    public int Id { get; set; }
    public string AsiAdi { get; set; } = "";
    public DateTime YapildigiTarih { get; set; }
    public DateTime? SonrakiDozTarihi { get; set; }

    public int EvcilHayvanId { get; set; }
    public EvcilHayvan? EvcilHayvan { get; set; }
}
