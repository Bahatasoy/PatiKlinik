using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace PatiKlinik.Models;

public class EvcilHayvan
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Ad boş olamaz")]
    public string Ad { get; set; } = "";

    [Required(ErrorMessage = "Tür seçin")]
    [Display(Name = "Tür")]
    public string Tur { get; set; } = "";

    [Required(ErrorMessage = "Irk boş olamaz")]
    [Display(Name = "Irk")]
    public string Irk { get; set; } = "";

    [DataType(DataType.Date)]
    [Display(Name = "Doğum Tarihi")]
    public DateTime DogumTarihi { get; set; } = DateTime.Today;

    [Range(0.1, 200, ErrorMessage = "Kilo 0.1 ile 200 arasında olmalı")]
    [Display(Name = "Kilo (kg)")]
    public double Kilo { get; set; }

    // hayvanin sahibi olan kullanicinin id'si. formdan gelmez, controller'da biz koyuyoruz
    [ValidateNever]
    public string SahipId { get; set; } = "";

    public List<AsiKaydi> Asilar { get; set; } = new();
}
