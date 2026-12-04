namespace PatiKlinik.Models;

public class Veteriner
{
    public int Id { get; set; }
    public string AdSoyad { get; set; } = "";
    public string Uzmanlik { get; set; } = "";

    // musait oldugu saatler, ornek: 9 - 17
    public int BaslamaSaati { get; set; }
    public int BitisSaati { get; set; }

    public List<Hizmet> Hizmetler { get; set; } = new();
}
