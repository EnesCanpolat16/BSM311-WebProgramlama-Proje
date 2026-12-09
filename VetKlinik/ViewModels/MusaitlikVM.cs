using System.ComponentModel.DataAnnotations;

namespace VetKlinik.ViewModels;

// Veterinere çalışma saati ekleme formu
public class MusaitlikVM
{
    // 0 = Pazar, 1 = Pazartesi ... 6 = Cumartesi (DayOfWeek sayıları)
    [Required(ErrorMessage = "{0} seçilmelidir.")]
    [Range(0, 6, ErrorMessage = "Geçerli bir gün seçiniz.")]
    [Display(Name = "Gün")]
    public int? Gun { get; set; }

    // Saatleri "09:00" biçiminde yazı olarak alıyoruz, kontrolcüde TimeSpan'e çeviriyoruz
    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [RegularExpression(@"^([01]\d|2[0-3]):[0-5]\d$", ErrorMessage = "{0} SS:DD biçiminde olmalıdır (örn. 09:00).")]
    [Display(Name = "Başlangıç saati")]
    public string? Baslangic { get; set; }

    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [RegularExpression(@"^([01]\d|2[0-3]):[0-5]\d$", ErrorMessage = "{0} SS:DD biçiminde olmalıdır (örn. 17:00).")]
    [Display(Name = "Bitiş saati")]
    public string? Bitis { get; set; }
}
