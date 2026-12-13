using System.ComponentModel.DataAnnotations;

namespace VetKlinik.ViewModels;

// Veterinerin muayene notu formu
public class MuayeneNotuVM
{
    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [StringLength(1000, MinimumLength = 3, ErrorMessage = "{0} {2} ile {1} karakter arasında olmalıdır.")]
    [Display(Name = "Muayene notu")]
    public string Metin { get; set; } = "";
}
