using System.ComponentModel.DataAnnotations;

namespace PatiKlinik.Models;

public class Veteriner
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Ad soyad boş olamaz")]
    [Display(Name = "Ad Soyad")]
    public string AdSoyad { get; set; } = "";

    [Required(ErrorMessage = "Uzmanlık seçin")]
    [Display(Name = "Uzmanlık")]
    public string Uzmanlik { get; set; } = "";

    [Range(0, 23, ErrorMessage = "0 ile 23 arası bir saat girin")]
    [Display(Name = "Başlama Saati")]
    public int BaslamaSaati { get; set; }

    [Range(1, 24, ErrorMessage = "1 ile 24 arası bir saat girin")]
    [Display(Name = "Bitiş Saati")]
    public int BitisSaati { get; set; }

    [EmailAddress(ErrorMessage = "Geçerli bir e-posta yazın")]
    [Display(Name = "E-posta")]
    public string? Eposta { get; set; }

    public List<Hizmet> Hizmetler { get; set; } = new();
}
