namespace PatiKlinik.Models;

public class EvcilHayvan
{
    public int Id { get; set; }
    public string Ad { get; set; } = "";
    public string Tur { get; set; } = "";
    public string Irk { get; set; } = "";
    public DateTime DogumTarihi { get; set; }
    public double Kilo { get; set; }

    // hayvanin sahibi olan kullanicinin id'si
    public string SahipId { get; set; } = "";

    public List<AsiKaydi> Asilar { get; set; } = new();
}
