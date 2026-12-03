namespace VetKlinik.Models;

// Üyenin evcil hayvanı
public class EvcilHayvan
{
    public int Id { get; set; }
    public string Ad { get; set; } = "";
    public string Tur { get; set; } = "";   // kedi, köpek vb.
    public string? Irk { get; set; }
    public DateTime DogumTarihi { get; set; }
    public decimal Kilo { get; set; }
    public string? FotoYolu { get; set; }

    // Hayvanın sahibi (giriş yapan üyenin id'si)
    public string SahipId { get; set; } = "";

    public List<AsiKaydi> Asilar { get; set; } = new();
    public List<Randevu> Randevular { get; set; } = new();
}
