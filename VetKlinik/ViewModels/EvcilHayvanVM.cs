using System.ComponentModel.DataAnnotations;

namespace VetKlinik.ViewModels;

// Evcil hayvan ekleme ve düzenleme formu.
// SahipId burada yok: sahibi formdan değil, giriş yapan kullanıcıdan alıyoruz.
public class EvcilHayvanVM
{
    // Formdaki tür listesi (kullanıcı başka bir şey yazamasın)
    public static readonly string[] Turler = { "Kedi", "Köpek", "Kuş", "Tavşan", "Hamster", "Diğer" };

    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "{0} {2} ile {1} karakter arasında olmalıdır.")]
    [Display(Name = "Adı")]
    public string Ad { get; set; } = "";

    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [StringLength(30, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    [Display(Name = "Türü")]
    public string Tur { get; set; } = "";

    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [StringLength(50, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    [Display(Name = "Irkı")]
    public string Irk { get; set; } = "";

    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [Range(0.1, 200.0, ErrorMessage = "{0} {1} ile {2} arasında olmalıdır.")]
    [Display(Name = "Kilosu (kg)")]
    public decimal? Kilo { get; set; }

    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [DataType(DataType.Date)]
    [Display(Name = "Doğum tarihi")]
    public DateTime? DogumTarihi { get; set; }
}
