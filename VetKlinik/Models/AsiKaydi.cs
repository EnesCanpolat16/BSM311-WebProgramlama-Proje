namespace VetKlinik.Models;

// Hayvana yapılan aşı kaydı
public class AsiKaydi
{
    public int Id { get; set; }
    public int EvcilHayvanId { get; set; }
    public EvcilHayvan? EvcilHayvan { get; set; }

    public string AsiAdi { get; set; } = "";
    public DateTime YapilmaTarihi { get; set; }
    public DateTime? SonrakiDozTarihi { get; set; }   // boş olabilir
}
