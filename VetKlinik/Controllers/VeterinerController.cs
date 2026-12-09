using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Models;
using VetKlinik.ViewModels;

namespace VetKlinik.Controllers;

// Veteriner listesini herkes görebilir, ekleme / düzenleme / silme sadece Admin yapabilir
[Authorize(Roles = "Admin")]
public class VeterinerController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<IdentityUser> _userManager;

    public VeterinerController(ApplicationDbContext db, UserManager<IdentityUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    // GET /Veteriner
    [AllowAnonymous]
    public IActionResult Index()
    {
        ViewData["Title"] = "Veterinerler";
        var veterinerler = _db.Veterinerler
            .Include(v => v.Hizmetler)
            .OrderBy(v => v.AdSoyad)
            .ToList();
        return View(veterinerler);
    }

    // GET /Veteriner/Detay/3
    [AllowAnonymous]
    public IActionResult Detay(int id)
    {
        var veteriner = _db.Veterinerler
            .Include(v => v.Hizmetler)
            .Include(v => v.Musaitlikler)
            .FirstOrDefault(v => v.Id == id);

        if (veteriner == null)
            return NotFound();

        ViewData["Title"] = veteriner.AdSoyad;
        return View(veteriner);
    }

    // GET /Veteriner/Ekle
    [HttpGet]
    public IActionResult Ekle()
    {
        ViewData["Title"] = "Veteriner ekle";
        var vm = new VeterinerEkleVM { Hizmetler = HizmetSecimleri(null) };
        return View(vm);
    }

    // POST /Veteriner/Ekle
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle(VeterinerEkleVM girdi)
    {
        ViewData["Title"] = "Veteriner ekle";

        // İş kuralı: aynı e-postayla ikinci hesap açılamaz
        var eposta = girdi.Eposta?.Trim();
        if (!string.IsNullOrEmpty(eposta) && await _userManager.FindByEmailAsync(eposta) != null)
            ModelState.AddModelError(nameof(VeterinerEkleVM.Eposta), "Bu e-posta ile kayıtlı bir kullanıcı zaten var.");

        if (!ModelState.IsValid)
            return View(girdi);

        // 1) Veterinerin giriş hesabını oluştur
        var kullanici = new IdentityUser { UserName = eposta, Email = eposta, EmailConfirmed = true };
        var sonuc = await _userManager.CreateAsync(kullanici, girdi.Sifre);
        if (!sonuc.Succeeded)
        {
            foreach (var hata in sonuc.Errors)
                ModelState.AddModelError("", hata.Description);
            return View(girdi);
        }
        await _userManager.AddToRoleAsync(kullanici, "Veteriner");

        // 2) Veteriner kaydını hesaba bağlayarak oluştur
        var veteriner = new Veteriner
        {
            AdSoyad = girdi.AdSoyad.Trim(),
            Uzmanlik = girdi.Uzmanlik,
            KullaniciId = kullanici.Id
        };
        HizmetleriAta(veteriner, girdi.Hizmetler);
        _db.Veterinerler.Add(veteriner);
        _db.SaveChanges();

        TempData["Mesaj"] = $"{veteriner.AdSoyad} eklendi.";
        return RedirectToAction(nameof(Index));
    }

    // GET /Veteriner/Duzenle/3
    [HttpGet]
    public IActionResult Duzenle(int id)
    {
        var veteriner = _db.Veterinerler
            .Include(v => v.Hizmetler)
            .FirstOrDefault(v => v.Id == id);

        if (veteriner == null)
            return NotFound();

        ViewData["Title"] = "Veteriner düzenle";
        ViewData["VeterinerId"] = id;

        var vm = new VeterinerVM
        {
            AdSoyad = veteriner.AdSoyad,
            Uzmanlik = veteriner.Uzmanlik,
            Hizmetler = HizmetSecimleri(veteriner.Hizmetler.Select(h => h.Id))
        };
        return View(vm);
    }

    // POST /Veteriner/Duzenle/3
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Duzenle(int id, VeterinerVM girdi)
    {
        // Include şart: eski hizmet listesini bilmeliyiz ki farkı kaydedebilsin
        var veteriner = _db.Veterinerler
            .Include(v => v.Hizmetler)
            .FirstOrDefault(v => v.Id == id);

        if (veteriner == null)
            return NotFound();

        ViewData["Title"] = "Veteriner düzenle";
        ViewData["VeterinerId"] = id;

        if (!ModelState.IsValid)
            return View(girdi);

        veteriner.AdSoyad = girdi.AdSoyad.Trim();
        veteriner.Uzmanlik = girdi.Uzmanlik;
        HizmetleriAta(veteriner, girdi.Hizmetler);
        _db.SaveChanges();

        TempData["Mesaj"] = $"{veteriner.AdSoyad} güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    // GET /Veteriner/Sil/3
    [HttpGet]
    public IActionResult Sil(int id)
    {
        var veteriner = _db.Veterinerler.Find(id);
        if (veteriner == null)
            return NotFound();

        ViewData["Title"] = "Veteriner sil";
        return View(veteriner);
    }

    // POST /Veteriner/SilOnay/3
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SilOnay(int id)
    {
        var veteriner = _db.Veterinerler.Find(id);
        if (veteriner == null)
            return NotFound();

        // Randevusu olan veteriner silinirse randevular da silinirdi, izin vermiyoruz
        if (_db.Randevular.Any(r => r.VeterinerId == id))
        {
            TempData["Hata"] = $"{veteriner.AdSoyad} için randevu kayıtları olduğundan silinemez.";
            return RedirectToAction(nameof(Index));
        }

        var kullaniciId = veteriner.KullaniciId;
        _db.Veterinerler.Remove(veteriner);
        _db.SaveChanges();

        // Giriş hesabı da silinsin
        if (kullaniciId != null)
        {
            var kullanici = await _userManager.FindByIdAsync(kullaniciId);
            if (kullanici != null)
                await _userManager.DeleteAsync(kullanici);
        }

        TempData["Mesaj"] = $"{veteriner.AdSoyad} silindi.";
        return RedirectToAction(nameof(Index));
    }

    // Formdaki hizmet checkbox'larını hazırlar, seciliIdler işaretli gelir
    private List<HizmetSecimVM> HizmetSecimleri(IEnumerable<int>? seciliIdler)
    {
        var secili = seciliIdler?.ToList() ?? new List<int>();
        var hizmetler = _db.Hizmetler.OrderBy(h => h.Ad).ToList();

        return hizmetler
            .Select(h => new HizmetSecimVM { Id = h.Id, Ad = h.Ad, Secili = secili.Contains(h.Id) })
            .ToList();
    }

    // İşaretlenen hizmetleri veterinere bağlar (eski liste silinip yenisi konur)
    private void HizmetleriAta(Veteriner veteriner, List<HizmetSecimVM> secimler)
    {
        var idler = secimler.Where(s => s.Secili).Select(s => s.Id).ToList();
        var hizmetler = _db.Hizmetler.Where(h => idler.Contains(h.Id)).ToList();

        veteriner.Hizmetler.Clear();
        veteriner.Hizmetler.AddRange(hizmetler);
    }
}
