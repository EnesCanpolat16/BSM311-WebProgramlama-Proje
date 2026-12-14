using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Models;

namespace VetKlinik.Services;

// Aşı kayıtları iş kuralları. MVC, API ve MCP aynı sınıfı kullanır.
public class AsiServisi
{
    private readonly ApplicationDbContext _db;

    public AsiServisi(ApplicationDbContext db)
    {
        _db = db;
    }

    // Hayvanın bütün aşıları, yapılma tarihine göre
    public List<AsiKaydi> Liste(int hayvanId)
    {
        return _db.AsiKayitlari
            .Where(a => a.EvcilHayvanId == hayvanId)
            .OrderBy(a => a.YapilmaTarihi)
            .ToList();
    }

    // Bugünden sonraki doz tarihleri (yaklaşan aşılar)
    public List<AsiKaydi> YaklasanDozlar(int hayvanId)
    {
        return _db.AsiKayitlari
            .Where(a => a.EvcilHayvanId == hayvanId
                     && a.SonrakiDozTarihi != null
                     && a.SonrakiDozTarihi >= DateTime.Today)
            .OrderBy(a => a.SonrakiDozTarihi)
            .ToList();
    }
}
