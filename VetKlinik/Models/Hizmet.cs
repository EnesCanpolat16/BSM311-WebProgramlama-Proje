namespace VetKlinik.Models;

// Klinikte verilen hizmet (muayene, aşı, kısırlaştırma vb.)
public class Hizmet
{
    public int Id { get; set; }
    public string Ad { get; set; } = "";
    public int SureDakika { get; set; }
    public decimal Ucret { get; set; }
    public string? Aciklama { get; set; }

    public List<Veteriner> Veterinerler { get; set; } = new();
}
