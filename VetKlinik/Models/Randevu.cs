namespace VetKlinik.Models;

public enum RandevuDurumu
{
    Bekliyor,
    Onaylandi,
    Reddedildi,
    Tamamlandi
}

// Hayvanın veterinerden aldığı randevu
public class Randevu
{
    public int Id { get; set; }

    public int EvcilHayvanId { get; set; }
    public EvcilHayvan? EvcilHayvan { get; set; }

    public int HizmetId { get; set; }
    public Hizmet? Hizmet { get; set; }

    public int VeterinerId { get; set; }
    public Veteriner? Veteriner { get; set; }

    public DateTime BaslangicZamani { get; set; }
    public int SureDakika { get; set; }   // randevu alınırken hizmetten kopyalanır
    public decimal Ucret { get; set; }    // hizmetin fiyatı sonra değişse de eski randevu bozulmasın

    public RandevuDurumu Durum { get; set; } = RandevuDurumu.Bekliyor;
    public string? MuayeneNotu { get; set; }
    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
}
