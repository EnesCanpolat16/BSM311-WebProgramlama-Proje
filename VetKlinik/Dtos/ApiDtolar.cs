using System.ComponentModel.DataAnnotations;

namespace VetKlinik.Dtos;

// API dışarıya entity değil, sadece gereken alanları içeren bu DTO'ları döndürür.

public class VeterinerDto
{
    public int Id { get; set; }
    public string AdSoyad { get; set; } = "";
    public string? Uzmanlik { get; set; }
    public List<string> Hizmetler { get; set; } = new();
}

public class UygunVeterinerDto
{
    public int Id { get; set; }
    public string AdSoyad { get; set; } = "";
    public List<string> Saatler { get; set; } = new();   // "HH:mm" biçiminde boş saatler
}

public class AsiDto
{
    public string AsiAdi { get; set; } = "";
    public DateTime YapilmaTarihi { get; set; }
    public DateTime? SonrakiDozTarihi { get; set; }
}

public class AsiTakvimiDto
{
    public string HayvanAdi { get; set; } = "";
    public List<AsiDto> Asilar { get; set; } = new();
    public List<AsiDto> YaklasanDozlar { get; set; } = new();
}

public class HizmetOzetiDto
{
    public string HizmetAdi { get; set; } = "";
    public int RandevuSayisi { get; set; }
    public decimal Ciro { get; set; }
}

// Randevu oluşturma isteği (POST gövdesi)
public class RandevuOlusturDto
{
    [Required]
    public int EvcilHayvanId { get; set; }
    [Required]
    public int HizmetId { get; set; }
    [Required]
    public int VeterinerId { get; set; }
    [Required]
    public DateTime Zaman { get; set; }
}

// Oluşturulan randevunun cevabı
public class RandevuDto
{
    public int Id { get; set; }
    public string Hayvan { get; set; } = "";
    public string Hizmet { get; set; } = "";
    public string Veteriner { get; set; } = "";
    public DateTime BaslangicZamani { get; set; }
    public int SureDakika { get; set; }
    public decimal Ucret { get; set; }
    public string Durum { get; set; } = "";
}
