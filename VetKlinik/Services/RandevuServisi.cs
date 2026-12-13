using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Models;

namespace VetKlinik.Services;

// Randevu iş kuralları burada. MVC, API ve MCP aynı sınıfı kullanır.
public class RandevuServisi
{
    private readonly ApplicationDbContext _db;

    public RandevuServisi(ApplicationDbContext db)
    {
        _db = db;
    }

    // sahipId verilirse sadece o üyenin hayvanlarının, veterinerId verilirse sadece o veterinerin randevuları gelir
    public List<Randevu> Liste(string? sahipId = null, int? veterinerId = null)
    {
        var sorgu = _db.Randevular
            .Include(r => r.EvcilHayvan)
            .Include(r => r.Hizmet)
            .Include(r => r.Veteriner)
            .AsQueryable();

        if (sahipId != null)
            sorgu = sorgu.Where(r => r.EvcilHayvan!.SahipId == sahipId);
        if (veterinerId != null)
            sorgu = sorgu.Where(r => r.VeterinerId == veterinerId);

        return sorgu.OrderByDescending(r => r.BaslangicZamani).ToList();
    }

    // Randevu verilebilirse null, verilemezse nedenini yazan mesajı döndürür
    public string? UygunMu(int veterinerId, int hizmetId, DateTime baslangic)
    {
        if (baslangic <= DateTime.Now)
            return "Geçmiş bir zamana randevu alınamaz.";

        var hizmet = _db.Hizmetler.Find(hizmetId);
        if (hizmet == null)
            return "Hizmet bulunamadı.";

        var veteriner = _db.Veterinerler
            .Include(v => v.Hizmetler)
            .Include(v => v.Musaitlikler)
            .FirstOrDefault(v => v.Id == veterinerId);
        if (veteriner == null)
            return "Veteriner bulunamadı.";

        if (!veteriner.Hizmetler.Any(h => h.Id == hizmetId))
            return "Bu veteriner seçilen hizmeti vermiyor.";

        // Randevu, veterinerin o günkü çalışma saatlerinden birine tamamen sığmalı
        var baslangicSaati = baslangic.TimeOfDay;
        var bitisSaati = baslangicSaati + TimeSpan.FromMinutes(hizmet.SureDakika);
        var calisiyor = veteriner.Musaitlikler.Any(m =>
            m.Gun == baslangic.DayOfWeek && m.BaslangicSaati <= baslangicSaati && m.BitisSaati >= bitisSaati);
        if (!calisiyor)
            return "Veteriner bu gün ve saatte çalışmıyor.";

        // Aynı günkü diğer randevularla çakışma. Reddedilenler yer kaplamaz.
        var bitis = baslangic.AddMinutes(hizmet.SureDakika);
        var gunlukRandevular = _db.Randevular
            .Where(r => r.VeterinerId == veterinerId
                     && r.Durum != RandevuDurumu.Reddedildi
                     && r.BaslangicZamani >= baslangic.Date
                     && r.BaslangicZamani < baslangic.Date.AddDays(1))
            .ToList();

        foreach (var r in gunlukRandevular)
        {
            var rBitis = r.BaslangicZamani.AddMinutes(r.SureDakika);
            if (r.BaslangicZamani < bitis && rBitis > baslangic)
                return $"Veterinerin {r.BaslangicZamani:HH:mm} - {rBitis:HH:mm} arasında başka bir randevusu var.";
        }

        return null;
    }

    // Hayvanın sahibi kontrolünü çağıran yapar. Burada sadece randevu kuralları kontrol edilir.
    public (Randevu? randevu, string? hata) Olustur(int evcilHayvanId, int hizmetId, int veterinerId, DateTime baslangic)
    {
        var hata = UygunMu(veterinerId, hizmetId, baslangic);
        if (hata != null)
            return (null, hata);

        var hizmet = _db.Hizmetler.Find(hizmetId)!;
        var randevu = new Randevu
        {
            EvcilHayvanId = evcilHayvanId,
            HizmetId = hizmetId,
            VeterinerId = veterinerId,
            BaslangicZamani = baslangic,
            SureDakika = hizmet.SureDakika,   // hizmet sonra değişse de bu randevu bozulmasın
            Ucret = hizmet.Ucret,
            Durum = RandevuDurumu.Bekliyor
        };
        _db.Randevular.Add(randevu);
        _db.SaveChanges();

        return (randevu, null);
    }

    // Id ile randevu bulur. veterinerId veya sahipId verilirse sadece o kişinin randevusu bulunur.
    public Randevu? Bul(int id, int? veterinerId = null, string? sahipId = null)
    {
        var sorgu = _db.Randevular
            .Include(r => r.EvcilHayvan)
            .Include(r => r.Hizmet)
            .Include(r => r.Veteriner)
            .Where(r => r.Id == id);

        if (veterinerId != null)
            sorgu = sorgu.Where(r => r.VeterinerId == veterinerId);
        if (sahipId != null)
            sorgu = sorgu.Where(r => r.EvcilHayvan!.SahipId == sahipId);

        return sorgu.FirstOrDefault();
    }

    // Sadece onay bekleyen randevu onaylanabilir. Başarılıysa null, değilse hata mesajı döner.
    public string? Onayla(Randevu randevu)
    {
        if (randevu.Durum != RandevuDurumu.Bekliyor)
            return "Sadece onay bekleyen randevular onaylanabilir.";

        randevu.Durum = RandevuDurumu.Onaylandi;
        _db.SaveChanges();
        return null;
    }

    public string? Reddet(Randevu randevu)
    {
        if (randevu.Durum != RandevuDurumu.Bekliyor)
            return "Sadece onay bekleyen randevular reddedilebilir.";

        randevu.Durum = RandevuDurumu.Reddedildi;
        _db.SaveChanges();
        return null;
    }

    // Sadece onaylanmış randevu tamamlanabilir
    public string? Tamamla(Randevu randevu)
    {
        if (randevu.Durum != RandevuDurumu.Onaylandi)
            return "Sadece onaylanmış randevular tamamlanabilir.";

        randevu.Durum = RandevuDurumu.Tamamlandi;
        _db.SaveChanges();
        return null;
    }

    // Muayene notu sadece tamamlanan randevuya yazılır
    public string? NotKaydet(Randevu randevu, string not)
    {
        if (randevu.Durum != RandevuDurumu.Tamamlandi)
            return "Muayene notu sadece tamamlanan randevulara yazılabilir.";

        randevu.MuayeneNotu = not;
        _db.SaveChanges();
        return null;
    }
}
