using System.ComponentModel.DataAnnotations;

namespace VetKlinik.ViewModels;

// Formdaki bir hizmet satırı (checkbox)
public class HizmetSecimVM
{
    public int Id { get; set; }
    public string Ad { get; set; } = "";
    public bool Secili { get; set; }
}

// Veteriner düzenleme formu. Ekleme formu bunu genişletiyor (VeterinerEkleVM).
public class VeterinerVM
{
    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [StringLength(80, MinimumLength = 3, ErrorMessage = "{0} {2} ile {1} karakter arasında olmalıdır.")]
    [Display(Name = "Ad soyad")]
    public string AdSoyad { get; set; } = "";

    [StringLength(80, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    [Display(Name = "Uzmanlık")]
    public string? Uzmanlik { get; set; }

    public List<HizmetSecimVM> Hizmetler { get; set; } = new();
}

// Yeni veteriner eklenirken giriş hesabı için e-posta ve şifre de istenir
public class VeterinerEkleVM : VeterinerVM
{
    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
    [StringLength(100, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    [Display(Name = "E-posta (giriş için)")]
    public string Eposta { get; set; } = "";

    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "{0} {2} ile {1} karakter arasında olmalıdır.")]
    [DataType(DataType.Password)]
    [Display(Name = "Şifre")]
    public string Sifre { get; set; } = "";
}
