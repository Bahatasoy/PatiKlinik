namespace PatiKlinik.Models;

// API disariya veritabani siniflarini degil bu sade kopyalari (DTO) verir.
// boylece SahipId gibi alanlar disari sizmaz, iliskiler de sonsuz donguye girmez
public record HekimDto(int Id, string AdSoyad, string Uzmanlik, string CalismaSaati, List<string> Hizmetler);

public record RandevuDto(int Id, string Hayvan, string Hizmet, string Hekim, DateTime Tarih, int SureDakika, int Ucret, string Durum);

public record HizmetRaporuDto(string Hizmet, int RandevuSayisi, int Ciro);

// POST /api/randevular govdesi
public record RandevuIstegi(int HayvanId, int VeterinerId, int HizmetId, DateTime Baslangic);
