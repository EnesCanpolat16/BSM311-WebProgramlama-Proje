using System.ComponentModel.DataAnnotations;

namespace VetKlinik.ViewModels;

// Hizmet ekleme ve düzenleme formunun alanları.
// Kurallar entity'de değil burada, formun kendi modelinde yazılı.
public class HizmetVM
{
    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [StringLength(60, MinimumLength = 2, ErrorMessage = "{0} {2} ile {1} karakter arasında olmalıdır.")]
    [Display(Name = "Hizmet adı")]
    public string Ad { get; set; } = "";

    // int? ve decimal?: boş bırakılırsa null gelir, [Required] bunu yakalar
    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [Range(5, 480, ErrorMessage = "{0} {1} ile {2} dakika arasında olmalıdır.")]
    [Display(Name = "Süre (dakika)")]
    public int? SureDakika { get; set; }

    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [Range(1.0, 100000.0, ErrorMessage = "{0} {1} ile {2} arasında olmalıdır.")]
    [Display(Name = "Ücret (TL)")]
    public decimal? Ucret { get; set; }

    [StringLength(300, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    [Display(Name = "Açıklama")]
    public string? Aciklama { get; set; }
}
