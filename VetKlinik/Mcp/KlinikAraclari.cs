using System.ComponentModel;
using System.Text;
using Microsoft.AspNetCore.Identity;
using ModelContextProtocol.Server;
using VetKlinik.Data;
using VetKlinik.Services;

namespace VetKlinik.Mcp;

// MCP araclari. Yapay zeka istemcisi (orn. MCP Inspector) bu araclari cagirir.
// Araclar yeni is kurali yazmaz, MVC ve API ile ayni servisleri kullanir.
[McpServerToolType]
public class KlinikAraclari
{
    private readonly ApplicationDbContext _db;
    private readonly RandevuServisi _randevuServisi;
    private readonly AsiServisi _asiServisi;
    private readonly UserManager<IdentityUser> _userManager;
    private readonly IHttpContextAccessor _http;

    public KlinikAraclari(ApplicationDbContext db, RandevuServisi randevuServisi,
        AsiServisi asiServisi, UserManager<IdentityUser> userManager, IHttpContextAccessor http)
    {
        _db = db;
        _randevuServisi = randevuServisi;
        _asiServisi = asiServisi;
        _userManager = userManager;
        _http = http;
    }

    private const string YetkiHatasi = "Yetkisiz. Istek basliginda gecerli e-posta ve sifre gonderin.";

    // Authorization: Basic base64(eposta:sifre) basligindan giris yapan kullaniciyi bulur.
    // Boylece araclar yalnizca o kullanicinin verisiyle calisir.
    private async Task<IdentityUser?> GirisYapanKullanici()
    {
        var baslik = _http.HttpContext?.Request.Headers["Authorization"].ToString();
        if (string.IsNullOrEmpty(baslik) || !baslik.StartsWith("Basic "))
            return null;

        string eposta, sifre;
        try
        {
            var kodlu = baslik.Substring("Basic ".Length);
            var cozulen = Encoding.UTF8.GetString(Convert.FromBase64String(kodlu));
            var parcalar = cozulen.Split(':', 2);
            eposta = parcalar[0];
            sifre = parcalar.Length > 1 ? parcalar[1] : "";
        }
        catch
        {
            return null;
        }

        var kullanici = await _userManager.FindByEmailAsync(eposta);
        if (kullanici == null) return null;
        if (!await _userManager.CheckPasswordAsync(kullanici, sifre)) return null;
        return kullanici;
    }

    [McpServerTool(Name = "uygun_saatler")]
    [Description("Bir hizmet ve tarih icin uygun veterinerleri ve bos randevu saatlerini listeler.")]
    public async Task<string> UygunSaatler(int hizmetId, DateTime tarih)
    {
        var kullanici = await GirisYapanKullanici();
        if (kullanici == null) return YetkiHatasi;

        var hizmet = _db.Hizmetler.Find(hizmetId);
        if (hizmet == null) return "Hizmet bulunamadi.";

        var liste = _randevuServisi.UygunVeterinerler(hizmetId, tarih);
        if (liste.Count == 0)
            return $"{tarih:dd.MM.yyyy} icin {hizmet.Ad} hizmetine uygun veteriner yok.";

        var sb = new StringBuilder();
        sb.AppendLine($"{tarih:dd.MM.yyyy} - {hizmet.Ad} icin uygun saatler:");
        foreach (var (vet, saatler) in liste)
        {
            var saatMetni = string.Join(", ", saatler.Select(s => s.ToString("HH:mm")));
            sb.AppendLine($"- {vet.AdSoyad} (veteriner id: {vet.Id}): {saatMetni}");
        }
        return sb.ToString();
    }

    [McpServerTool(Name = "asi_takvimi")]
    [Description("Giris yapan uyenin kendi hayvaninin asi gecmisini ve yaklasan dozlarini getirir.")]
    public async Task<string> AsiTakvimi(string hayvanAdi)
    {
        var kullanici = await GirisYapanKullanici();
        if (kullanici == null) return YetkiHatasi;

        // Hayvan sadece giris yapan uyenin kendi hayvanlari arasinda aranir
        var hayvan = _db.EvcilHayvanlar
            .FirstOrDefault(h => h.SahipId == kullanici.Id && h.Ad == hayvanAdi);
        if (hayvan == null) return $"Size ait '{hayvanAdi}' adinda bir hayvan bulunamadi.";

        var asilar = _asiServisi.Liste(hayvan.Id);
        var yaklasan = _asiServisi.YaklasanDozlar(hayvan.Id);

        var sb = new StringBuilder();
        sb.AppendLine($"{hayvan.Ad} asi takvimi:");
        if (asilar.Count == 0)
            sb.AppendLine("Kayitli asi yok.");
        foreach (var a in asilar)
        {
            var sonraki = a.SonrakiDozTarihi != null ? $" (sonraki doz: {a.SonrakiDozTarihi:dd.MM.yyyy})" : "";
            sb.AppendLine($"- {a.AsiAdi}: {a.YapilmaTarihi:dd.MM.yyyy}{sonraki}");
        }
        if (yaklasan.Count > 0)
        {
            sb.AppendLine("Yaklasan dozlar:");
            foreach (var a in yaklasan)
                sb.AppendLine($"- {a.AsiAdi}: {a.SonrakiDozTarihi:dd.MM.yyyy}");
        }
        return sb.ToString();
    }

    [McpServerTool(Name = "randevu_olustur")]
    [Description("Giris yapan uyenin hayvani icin randevu olusturur. Randevu 'Bekliyor' durumunda kaydedilir. Cakisma varsa nedenini aciklar.")]
    public async Task<string> RandevuOlustur(string hayvanAdi, int hizmetId, int veterinerId, DateTime zaman)
    {
        var kullanici = await GirisYapanKullanici();
        if (kullanici == null) return YetkiHatasi;

        var hayvan = _db.EvcilHayvanlar
            .FirstOrDefault(h => h.SahipId == kullanici.Id && h.Ad == hayvanAdi);
        if (hayvan == null) return $"Size ait '{hayvanAdi}' adinda bir hayvan bulunamadi.";

        var (randevu, hata) = _randevuServisi.Olustur(hayvan.Id, hizmetId, veterinerId, zaman);
        if (hata != null) return "Randevu olusturulamadi: " + hata;

        return $"Randevu olusturuldu. No: {randevu!.Id}, Zaman: {randevu.BaslangicZamani:dd.MM.yyyy HH:mm}, Durum: Bekliyor.";
    }
}
