using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace PatiKlinik.Models;

public class AsiKaydi
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Aşı adı boş olamaz")]
    public string AsiAdi { get; set; } = "";

    [DataType(DataType.Date)]
    public DateTime YapildigiTarih { get; set; }

    [DataType(DataType.Date)]
    public DateTime? SonrakiDozTarihi { get; set; }

    public int EvcilHayvanId { get; set; }

    [ValidateNever]
    public EvcilHayvan? EvcilHayvan { get; set; }
}
