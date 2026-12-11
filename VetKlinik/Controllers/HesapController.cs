using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.ViewModels;

namespace VetKlinik.Controllers;

// Kayıt, giriş ve çıkış işlemleri
public class HesapController : Controller
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly SignInManager<IdentityUser> _signInManager;

    public HesapController(UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    // GET /Hesap/Kayit
    [HttpGet]
    public IActionResult Kayit()
    {
        ViewData["Title"] = "Kayıt ol";
        return View(new KayitVM());
    }

    // POST /Hesap/Kayit
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Kayit(KayitVM girdi)
    {
        ViewData["Title"] = "Kayıt ol";

        var eposta = girdi.Eposta?.Trim();
        if (!string.IsNullOrEmpty(eposta) && await _userManager.FindByEmailAsync(eposta) != null)
            ModelState.AddModelError(nameof(KayitVM.Eposta), "Bu e-posta ile kayıtlı bir kullanıcı zaten var.");

        if (!ModelState.IsValid)
            return View(girdi);

        var kullanici = new IdentityUser { UserName = eposta, Email = eposta, EmailConfirmed = true };
        var sonuc = await _userManager.CreateAsync(kullanici, girdi.Sifre);
        if (!sonuc.Succeeded)
        {
            foreach (var hata in sonuc.Errors)
                ModelState.AddModelError("", hata.Description);
            return View(girdi);
        }

        // Kayıt olan herkes "Uye" olur. Admin ve Veteriner rolü buradan verilmez.
        await _userManager.AddToRoleAsync(kullanici, "Uye");

        await _signInManager.SignInAsync(kullanici, isPersistent: false);
        TempData["Mesaj"] = "Kayıt tamamlandı, hoş geldiniz. Şimdi evcil hayvanınızı ekleyebilirsiniz.";
        return RedirectToAction("Index", "EvcilHayvan");
    }

    // GET /Hesap/Giris
    [HttpGet]
    public IActionResult Giris(string? returnUrl = null)
    {
        ViewData["Title"] = "Giriş";
        ViewData["ReturnUrl"] = returnUrl;
        return View(new GirisVM());
    }

    // POST /Hesap/Giris
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Giris(GirisVM girdi, string? returnUrl = null)
    {
        ViewData["Title"] = "Giriş";
        ViewData["ReturnUrl"] = returnUrl;

        if (!ModelState.IsValid)
            return View(girdi);

        // Kullanıcı adı olarak e-postayı kullanıyoruz
        var sonuc = await _signInManager.PasswordSignInAsync(
            girdi.Eposta.Trim(), girdi.Sifre, false, lockoutOnFailure: false);

        if (!sonuc.Succeeded)
        {
            ModelState.AddModelError("", "E-posta veya şifre hatalı.");
            return View(girdi);
        }

        // Sadece kendi sitemizdeki adreslere yönlendir (başka siteye yönlendirmeyi engeller)
        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return LocalRedirect(returnUrl);

        return RedirectToAction("Index", "Home");
    }

    // POST /Hesap/Cikis
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cikis()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    // GET /Hesap/ErisimEngellendi (yetkisiz sayfaya girilince)
    public IActionResult ErisimEngellendi()
    {
        ViewData["Title"] = "Erişim engellendi";
        return View();
    }
}
