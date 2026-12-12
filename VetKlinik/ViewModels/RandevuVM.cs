using System.ComponentModel.DataAnnotations;

namespace VetKlinik.ViewModels;

// Üyenin randevu alma formu.
// Süre, ücret ve durum formdan gelmez, serviste hizmetten alınır.
public class RandevuVM
{
    [Required(ErrorMessage = "{0} seçiniz.")]
    [Display(Name = "Hayvan")]
    public int? EvcilHayvanId { get; set; }

    [Required(ErrorMessage = "{0} seçiniz.")]
    [Display(Name = "Hizmet")]
    public int? HizmetId { get; set; }

    [Required(ErrorMessage = "{0} seçiniz.")]
    [Display(Name = "Veteriner")]
    public int? VeterinerId { get; set; }

    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [DataType(DataType.DateTime)]
    [Display(Name = "Tarih ve saat")]
    public DateTime? Zaman { get; set; }
}
