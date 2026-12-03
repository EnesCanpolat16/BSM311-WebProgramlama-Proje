namespace VetKlinik.Models;

// Klinikte çalışan veteriner hekim
public class Veteriner
{
    public int Id { get; set; }
    public string AdSoyad { get; set; } = "";
    public string? Uzmanlik { get; set; }   // örn: küçük hayvan, cerrahi

    // Veterinerin giriş yaptığı kullanıcı hesabı
    public string? KullaniciId { get; set; }

    public List<Hizmet> Hizmetler { get; set; } = new();
    public List<Musaitlik> Musaitlikler { get; set; } = new();
    public List<Randevu> Randevular { get; set; } = new();
}
