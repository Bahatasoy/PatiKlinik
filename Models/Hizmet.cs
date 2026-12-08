using System.ComponentModel.DataAnnotations;

namespace PatiKlinik.Models;

public class Hizmet
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Hizmet adı boş olamaz")]
    [Display(Name = "Hizmet Adı")]
    public string Ad { get; set; } = "";

    [Required(ErrorMessage = "Süre boş olamaz")]
    [Range(5, 300, ErrorMessage = "Süre 5 ile 300 dakika arasında olmalı")]
    [Display(Name = "Süre (dk)")]
    public int SureDakika { get; set; }

    [Required(ErrorMessage = "Ücret boş olamaz")]
    [Range(1, 100000, ErrorMessage = "Ücret 1 TL'den az olamaz")]
    [Display(Name = "Ücret (TL)")]
    public int Ucret { get; set; }

    public List<Veteriner> Veterinerler { get; set; } = new();
}
