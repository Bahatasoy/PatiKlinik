using System.ComponentModel.DataAnnotations;

namespace PatiKlinik.Models;

// giris ve kayit formu ayni iki alani kullaniyor
public class HesapGirdisi
{
    [Required(ErrorMessage = "E-posta boş olamaz")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta yazın")]
    [Display(Name = "E-posta")]
    public string Eposta { get; set; } = "";

    [Required(ErrorMessage = "Şifre boş olamaz")]
    [DataType(DataType.Password)]
    [Display(Name = "Şifre")]
    public string Sifre { get; set; } = "";
}
