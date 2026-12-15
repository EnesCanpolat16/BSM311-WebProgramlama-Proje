# Veteriner Kliniği Randevu ve Hasta Takip Sistemi

**Ders:** BSM311 Web Programlama
**Öğrenci:** G231210050 - Enes Canpolaten
**Ders Grubu:** 2. Öğretim A
**GitHub:** https://github.com/EnesCanpolat16/BSM311-WebProgramlama-Proje

## 1. Proje Hakkında

Tek şubeli bir veteriner kliniği için geliştirilmiş randevu ve hasta takip sistemidir. Üyeler evcil hayvanlarını kaydeder, veterinerin uygun olduğu saate randevu alır. Veteriner kendi randevularını onaylar ya da reddeder, tamamlanan randevulara muayene notu yazar. Admin hizmetleri, veterinerleri ve çalışma saatlerini yönetir.

Proje üç yoldan kullanılabilir. Üçü de aynı servis katmanını (`RandevuServisi`, `AsiServisi`) kullanır, bu yüzden çakışma ve uygunluk kuralları tek yerde durur:

- **MVC web sitesi:** kullanıcıların kullandığı sayfalar
- **REST API:** `/api/...` adresleri, JSON döner
- **MCP sunucusu:** `/mcp` adresi, yapay zekâ istemcileri için araçlar sunar

**Kullanılan teknolojiler:** ASP.NET Core MVC (.NET 10), Entity Framework Core (Code First), SQLite, ASP.NET Core Identity, ModelContextProtocol.AspNetCore

## 2. Roller

| Rol | Yapabilecekleri |
|---|---|
| **Üye** | Kayıt olur, evcil hayvanını ekler, randevu alır, kendi randevularını ve muayene notlarını görür |
| **Veteriner** | Kendi randevularını onaylar/reddeder, tamamlar, tamamlanan randevulara muayene notu yazar, aşı kaydı girer |
| **Admin** | Admin paneli, hizmet/veteriner/müsaitlik yönetimi, tüm randevuları görme |

Bir üye başka bir üyenin hayvanını veya randevusunu adres satırında id değiştirerek göremez (404 döner).

## 3. Çalıştırma

```
cd VetKlinik
dotnet run
```

Uygulama açılırken veritabanını (`app.db`) kendi oluşturur, rolleri ve admin hesabını ekler. Adres: `http://localhost:5276`

**Admin hesabı:** `G231210050@sakarya.edu.tr` / `sau`

Üye hesabı "Kayıt ol" sayfasından açılır. Veteriner hesabı admin panelinden "Veterinerler" sayfasında e-posta ve şifre ile eklenir.

## 4. Veritabanı (ER Diyagramı)

```mermaid
erDiagram
    AspNetUsers ||--o{ EvcilHayvan : "sahibi"
    AspNetUsers ||--o| Veteriner : "hesabi"
    EvcilHayvan ||--o{ AsiKaydi : "asilari"
    EvcilHayvan ||--o{ Randevu : "randevulari"
    Veteriner ||--o{ Randevu : "verir"
    Hizmet ||--o{ Randevu : "hizmeti"
    Veteriner ||--o{ Musaitlik : "calisma saati"
    Veteriner }o--o{ Hizmet : "sunar"

    EvcilHayvan {
        int Id
        string Ad
        string Tur
        string Irk
        decimal Kilo
        datetime DogumTarihi
        string SahipId
    }
    AsiKaydi {
        int Id
        int EvcilHayvanId
        string AsiAdi
        datetime YapilmaTarihi
        datetime SonrakiDozTarihi
    }
    Hizmet {
        int Id
        string Ad
        int SureDakika
        decimal Ucret
        string Aciklama
    }
    Veteriner {
        int Id
        string AdSoyad
        string Uzmanlik
        string KullaniciId
    }
    Musaitlik {
        int Id
        int VeterinerId
        int Gun
        time BaslangicSaati
        time BitisSaati
    }
    Randevu {
        int Id
        int EvcilHayvanId
        int HizmetId
        int VeterinerId
        datetime BaslangicZamani
        int SureDakika
        decimal Ucret
        int Durum
        string MuayeneNotu
    }
```

Randevu durumları: Bekliyor, Onaylandı, Reddedildi, Tamamlandı. Randevu alınırken hizmetin süresi ve ücreti randevuya kopyalanır, hizmet sonradan değişse de eski randevu bozulmaz.

## 5. REST API

DTO sınıfları kullanılır, veritabanı modelleri dışarı verilmez. Giriş için sitedeki oturum (cookie) kullanılır. Giriş yapılmamışsa `401`, rol uygun değilse `403` döner.

| Metot | Adres | Yetki | Açıklama |
|---|---|---|---|
| GET | `/api/veterinerler` | Herkes | Tüm veterinerler |
| GET | `/api/veterinerler/uygun?hizmetId=2&tarih=2026-12-21` | Herkes | Bir hizmet ve tarih için uygun veterinerler ve boş saatleri |
| GET | `/api/hayvanlar/{id}/asilar` | Giriş yapmış kullanıcı | Hayvanın aşı geçmişi ve yaklaşan dozları |
| GET | `/api/raporlar/hizmet-ozeti` | Admin | Hizmet türüne göre randevu sayısı ve ciro |
| POST | `/api/randevular` | Üye | Yeni randevu oluşturur (Bekliyor durumunda) |

**HTTP kodları:** `200` başarılı, `201` oluşturuldu, `400` kural ihlali (çakışma gibi), `401` giriş yok, `403` yetki yok, `404` kayıt bulunamadı

### Örnek istekler ve cevaplar

**GET /api/veterinerler** → `200`

```json
[
  {
    "id": 1,
    "adSoyad": "enes canpolat",
    "uzmanlik": "memeli hayvanlar",
    "hizmetler": ["muayne"]
  }
]
```

**GET /api/veterinerler/uygun?hizmetId=2&tarih=2026-12-21** → `200`

```json
[
  {
    "id": 1,
    "adSoyad": "enes canpolat",
    "saatler": ["09:00", "09:30", "10:00", "10:30", "11:00"]
  }
]
```

Olmayan bir `hizmetId` için → `404` `Hizmet bulunamadı.`

**GET /api/hayvanlar/2/asilar** → `200`

```json
{
  "hayvanAdi": "tamer",
  "asilar": [
    { "asiAdi": "kuduz", "yapilmaTarihi": "2026-12-12T00:00:00", "sonrakiDozTarihi": "2027-01-10T00:00:00" }
  ],
  "yaklasanDozlar": [
    { "asiAdi": "kuduz", "yapilmaTarihi": "2026-12-12T00:00:00", "sonrakiDozTarihi": "2027-01-10T00:00:00" }
  ]
}
```

Üye başkasının hayvanı veya olmayan hayvan için → `404` alır (Admin ve Veteriner tüm hayvanlara bakabilir). Giriş yoksa → `401`.

**GET /api/raporlar/hizmet-ozeti** (Admin) → `200`

```json
[
  { "hizmetAdi": "muayne", "randevuSayisi": 4, "ciro": 300.0 }
]
```

Ciro sadece tamamlanan randevulardan hesaplanır, reddedilen randevular sayıya girmez. Üye girişiyle çağrılırsa → `403`.

**POST /api/randevular** (Üye)

İstek:

```json
{
  "evcilHayvanId": 2,
  "hizmetId": 2,
  "veterinerId": 1,
  "zaman": "2026-12-21T10:00:00"
}
```

Cevap → `201 Created`

```json
{
  "id": 4,
  "hayvan": "tamer",
  "hizmet": "muayne",
  "veteriner": "enes canpolat",
  "baslangicZamani": "2026-12-21T10:00:00",
  "sureDakika": 30,
  "ucret": 150.0,
  "durum": "Onay bekliyor"
}
```

Aynı saate tekrar randevu istenirse → `400`

```
Veterinerin 10:00 - 10:30 arasında başka bir randevusu var.
```

Başkasının hayvanı veya olmayan hayvan için → `404` `Hayvan bulunamadı.`

## 6. MCP Sunucusu

MCP sunucusu `http://localhost:5276/mcp` adresinde çalışır (Streamable HTTP). Araçlar `RandevuServisi` ve `AsiServisi`'ni kullanır.

**Yetkilendirme:** Her istekte `Authorization: Basic ...` başlığı (e-posta:şifre, base64) gönderilmelidir. Başlık yoksa ya da yanlışsa araçlar "Yetkisiz" cevabı verir. Araçlar sadece giriş yapan kullanıcının kendi hayvanlarıyla çalışır, başkasının hayvanı bulunamaz.

| Araç | Parametreler | Açıklama |
|---|---|---|
| `uygun_saatler` | `hizmetId`, `tarih` | O hizmet için uygun veterinerleri ve boş saatleri listeler |
| `asi_takvimi` | `hayvanAdi` | Kullanıcının kendi hayvanının aşı geçmişini ve yaklaşan dozlarını verir |
| `randevu_olustur` | `hayvanAdi`, `hizmetId`, `veterinerId`, `zaman` | Randevuyu "Bekliyor" durumunda kaydeder. Çakışma varsa nedenini açıklar (**veri yazan araç**) |

MCP Inspector ile test edildi (`npx @modelcontextprotocol/inspector`). Transport olarak Streamable HTTP seçildi, "Custom Headers" bölümüne `Authorization` başlığı eklendi.

**Araç listesi:**

![MCP araçları](ekran-goruntuleri/08-mcp-araclar.png)

**Başlık yokken yetkisiz cevabı:**

![MCP yetkisiz](ekran-goruntuleri/09-mcp-yetkisiz.png)

**randevu_olustur çağrısı:**

![randevu_olustur](ekran-goruntuleri/12-mcp-randevu-olustur.png)

**Aynı saat için tekrar çağrı (çakışma nedeni açıklanıyor):**

![Çakışma](ekran-goruntuleri/13-mcp-cakisma.png)
