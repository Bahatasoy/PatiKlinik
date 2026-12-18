# Pati Klinik - Veteriner Randevu ve Hasta Takip Sistemi

- Öğrenci No: G231210026
- Ad Soyad: İbrahim Baha Atasoy
- Ders Grubu: 2A
- GitHub: https://github.com/Bahatasoy/PatiKlinik

Web Programlama dersi proje ödevi (2026-2027 Güz).

## Proje hakkında

Tek bir veteriner kliniği için yaptım. Hayvan sahipleri siteye üye olup hayvanlarını ekliyor, her hayvanın aşı karnesini tutuyor ve hekimden randevu alıyor. Randevu önce "Bekliyor" olarak düşüyor, admin ya da randevunun hekimi onaylıyor veya reddediyor. Muayene bitince hekim not yazıp randevuyu kapatıyor, sahibi bu notu kendi ekranında görüyor.

Randevu alırken hizmet, hekim ve gün seçiliyor, o günün boş saatleri sıra fişi gibi listeleniyor. Hekimin çalışma saatleri, hizmetin süresi ve o hekimin diğer randevuları hesaba katılıyor, çakışan saat hiç gösterilmiyor. Elle istek atılsa bile sunucu tarafında aynı kontrol tekrar yapılıyor.

Kullandıklarım: ASP.NET Core MVC (.NET 10), Entity Framework Core (Code First, SQLite), ASP.NET Core Identity, Bootstrap 5, jQuery Validation, ModelContextProtocol.AspNetCore.

### Roller

| Rol | Ne yapabilir |
|---|---|
| Admin | Hizmet ve hekim ekler / düzenler / siler, bütün randevuları onaylar veya reddeder, yönetim panelini görür |
| Veteriner | Sadece kendisine gelen randevuları onaylar, reddeder, muayene notu girer |
| Üye | Hayvan ve aşı kaydı tutar, randevu alır, iptal eder. Sadece kendi kayıtlarını görür |

Her sorguda kaydın sahibine bakılıyor. Bir üye adres çubuğunda id değiştirse bile başkasının hayvanını, aşısını ya da randevusunu açamıyor, 404 alıyor.

### Çalıştırma

```
dotnet run
```

Veritabanı (`klinik.db`) ilk çalıştırmada migration'larla kendiliğinden oluşuyor. Hizmetler, 4 hekim ve hesaplar da hazır geliyor:

| Hesap | Şifre |
|---|---|
| g231210026@sakarya.edu.tr (Admin) | sau |
| baha@, talha@, eren@, egemen@patiklinik.com (Veteriner) | vet |

Üye hesabı için sitedeki "Üye Ol" sayfası kullanılıyor.

## Veritabanı modeli

```mermaid
erDiagram
    AspNetUsers ||--o{ EvcilHayvan : "sahibi"
    EvcilHayvan ||--o{ AsiKaydi : "asilari"
    EvcilHayvan ||--o{ Randevu : "randevulari"
    Veteriner ||--o{ Randevu : "bakar"
    Hizmet ||--o{ Randevu : "icin"
    Veteriner }o--o{ Hizmet : "HizmetVeteriner"

    Hizmet {
        int Id
        string Ad
        int SureDakika
        int Ucret
    }
    Veteriner {
        int Id
        string AdSoyad
        string Uzmanlik
        int BaslamaSaati
        int BitisSaati
        string Eposta
    }
    EvcilHayvan {
        int Id
        string Ad
        string Tur
        string Irk
        DateTime DogumTarihi
        double Kilo
        string SahipId
    }
    AsiKaydi {
        int Id
        string AsiAdi
        DateTime YapildigiTarih
        DateTime SonrakiDozTarihi
        int EvcilHayvanId
    }
    Randevu {
        int Id
        DateTime Tarih
        int SureDakika
        int Ucret
        string Durum
        string MuayeneNotu
        int EvcilHayvanId
        int VeterinerId
        int HizmetId
    }
```

- Bir hekim birden çok hizmet verebiliyor, bir hizmeti de birden çok hekim verebiliyor. Bunun için EF Core `HizmetVeteriner` ara tablosunu kendisi oluşturdu.
- Randevuda süre ve ücret ayrıca tutuluyor, çünkü hizmetin fiyatı sonradan değişse bile eski randevunun o günkü fiyatı kalmalı.
- `Durum` alanı: Bekliyor, Onaylandi, Reddedildi, Tamamlandi.
- Kullanıcılar ve roller Identity tablolarında (`AspNetUsers`, `AspNetRoles` ...).
- Randevusu olan hizmet ya da hekim silinemiyor, yoksa geçmiş randevular da giderdi.

## Ekran görüntüleri

Ana sayfa: çalışma saatleri, hizmetlerin kayan bandı, fiyat listesi ve hekimlerin saatleri:

![Ana sayfa](docs/ekran/ana-sayfa.jpg)

Hayvanlarım (her hayvan bir hasta dosyası, aşısı geciken hayvanın dosyasında hangi aşının geciktiği yazıyor):

![Hayvanlarım](docs/ekran/hayvanlarim.jpg)

Aşı karnesi:

![Aşı karnesi](docs/ekran/asi-karnesi.jpg)

Randevu alma, boş saatler:

![Randevu al](docs/ekran/randevu-al.jpg)

Randevularım:

![Randevularım](docs/ekran/randevularim.jpg)

Gelen randevular (admin ve hekim). Satırın solundaki çizginin rengi durumu gösteriyor, bekleyen randevuda karar seçilip kaydediliyor:

![Gelen randevular](docs/ekran/gelen-randevular.jpg)

Yönetim paneli:

![Yönetim paneli](docs/ekran/yonetim-paneli.jpg)

Hekimler ve hizmetler:

![Hekimler](docs/ekran/hekimler.jpg)

![Hizmetler](docs/ekran/hizmetler.jpg)

Giriş:

![Giriş](docs/ekran/giris.jpg)

## REST API

Hepsi `Controllers/KlinikApiController.cs` içinde. Veritabanı sınıfları yerine DTO dönüyor (`Models/ApiModelleri.cs`). Giriş isteyen uçlar için istekte `Authorization: Basic base64(eposta:sifre)` başlığı gönderiliyor (curl'de `-u eposta:sifre`). Giriş yoksa 401 dönüyor.

| Metot | Adres | Ne yapar | Kodlar |
|---|---|---|---|
| GET | `/api/hekimler` | Tüm hekimler. `?hizmetId=3` ile o hizmeti verenler (LINQ filtre) | 200 |
| GET | `/api/hekimler/{id}` | Tek hekim | 200, 404 |
| GET | `/api/bos-saatler?hizmetId=&veterinerId=&gun=` | O gün boş saatler | 200, 400, 404 |
| GET | `/api/randevularim` | Giriş yapanın randevuları | 200, 401 |
| POST | `/api/randevular` | Randevu açar, çakışma varsa sebebini döner | 201, 400, 401 |
| GET | `/api/rapor/hizmetler` | Hizmet türüne göre randevu sayısı ve ciro (LINQ GroupBy, sadece admin) | 200, 401, 403 |

Örnek: randevu açma

```
curl -u ayse@ornek.com:123 -H "Content-Type: application/json" \
     -d '{"hayvanId":1,"veterinerId":3,"hizmetId":2,"baslangic":"2026-12-26T09:00"}' \
     http://localhost:5243/api/randevular
```

Cevap (`201 Created`):

```json
{"id":7,"hayvan":"Pamuk","hizmet":"Aşı","hekim":"Eren Aktaş","tarih":"2026-12-26T09:00:00","sureDakika":15,"ucret":400,"durum":"Bekliyor"}
```

Aynı saate ikinci istek (`400 Bad Request`):

```json
{"hata":"Bu saatte hekimin başka bir randevusu var."}
```

Örnek: `GET /api/hekimler/1` (`200 OK`)

```json
{"id":1,"adSoyad":"Baha Atasoy","uzmanlik":"Küçük Hayvan","calismaSaati":"9:00-17:00","hizmetler":["Muayene","Aşı","Tıraş ve Bakım"]}
```

`GET /api/hekimler/99` → `404` `{"hata":"Böyle bir hekim yok."}`

## MCP sunucusu

Adres: `http://localhost:5243/mcp` (Streamable HTTP). Araçlar `Mcp/KlinikAraclari.cs` içinde. Uç giriş istiyor (API ile aynı Basic başlık), araçlar sadece giriş yapan kişinin hayvanlarına bakıyor. Randevu kuralları ayrıca yazılmadı, MVC sayfaları ve API'nin kullandığı `Services/RandevuServisi.cs` burada da kullanılıyor.

| Araç | Parametreler | Ne yapar |
|---|---|---|
| `uygun_saatler` | hizmetAdi, tarih | O gün o hizmeti veren hekimleri ve boş saatlerini listeler |
| `asi_takvimi` | hayvanAdi | Hayvanın geçmiş ve yaklaşan aşılarını gösterir (geciken varsa yazar) |
| `randevu_olustur` | hayvanAdi, hizmetAdi, hekimId, baslangic | "Bekliyor" randevu açar, olmazsa nedenini söyler (veri yazan araç) |

MCP Inspector ile denedim. Bağlanırken Custom Headers kısmına `Authorization: Basic ...` eklemek yeterli.

`asi_takvimi` çağrısı ("Pamuk'un bir sonraki aşısı ne zaman?"):

![MCP asi_takvimi](docs/ekran/mcp-asi-takvimi.jpg)

`randevu_olustur` çağrısı:

![MCP randevu_olustur](docs/ekran/mcp-randevu-olustur.jpg)
