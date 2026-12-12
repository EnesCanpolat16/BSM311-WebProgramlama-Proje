using System.ComponentModel.DataAnnotations;

namespace VetKlinik.ViewModels;

// Aşı ekleme ve düzenleme formu
public class AsiVM
{
    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [StringLength(60, MinimumLength = 2, ErrorMessage = "{0} {2} ile {1} karakter arasında olmalıdır.")]
    [Display(Name = "Aşı adı")]
    public string AsiAdi { get; set; } = "";

    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [DataType(DataType.Date)]
    [Display(Name = "Yapıldığı tarih")]
    public DateTime? YapilmaTarihi { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Sonraki doz tarihi")]
    public DateTime? SonrakiDozTarihi { get; set; }
}
