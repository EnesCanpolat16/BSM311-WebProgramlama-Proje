using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Models;
using VetKlinik.ViewModels;

namespace VetKlinik.Controllers;

// Giriş yapan herkes girebilir, ama kim neyi görür aşağıdaki kontrollerle belirlenir:
//   Üye:       sadece kendi hayvanlarını görür ve değiştirir
//   Veteriner: bütün hayvanları görür, değiştiremez
//   Admin:     bütün hayvanları görür ve değiştirir
[Authorize]
public class EvcilHayvanController : Controller
{
    private readonly ApplicationDbContext _db;

    public EvcilHayvanController(ApplicationDbContext db)
    {
        _db = db;
    }

    // Giriş yapan kullanıcının id'si
    private string? KullaniciId => User.FindFirstValue(ClaimTypes.NameIdentifier);

    // Hayvanı kim görebilir: sahibi, Veteriner, Admin
    private bool GorebilirMi(EvcilHayvan hayvan)
    {
        return hayvan.SahipId == KullaniciId || User.IsInRole("Admin") || User.IsInRole("Veteriner");
    }

    // Hayvanı kim değiştirebilir: sahibi ve Admin
    private bool DegistirebilirMi(EvcilHayvan hayvan)
    {
        return hayvan.SahipId == KullaniciId || User.IsInRole("Admin");
    }

    // GET /EvcilHayvan
    public IActionResult Index()
    {
        ViewData["Title"] = "Evcil hayvanlar";

        var hepsiniGorur = User.IsInRole("Admin") || User.IsInRole("Veteriner");
        var kullaniciId = KullaniciId;

        var sorgu = _db.EvcilHayvanlar.AsQueryable();
        if (!hepsiniGorur)
            sorgu = sorgu.Where(h => h.SahipId == kullaniciId);   // üye sadece kendi hayvanları

        var hayvanlar = sorgu.OrderBy(h => h.Ad).ToList();

        // Admin ve veterinere sahibin e-postası da gösterilecek
        ViewData["Sahipler"] = hepsiniGorur
            ? _db.Users.ToDictionary(u => u.Id, u => u.Email ?? "")
            : new Dictionary<string, string>();

        return View(hayvanlar);
    }

    // GET /EvcilHayvan/Detay/3
    public IActionResult Detay(int id)
    {
        var hayvan = _db.EvcilHayvanlar
            .Include(h => h.Asilar)
            .FirstOrDefault(h => h.Id == id);

        // Başkasının hayvanı için de 404 veriyoruz, böylece böyle bir kayıt olup olmadığı anlaşılmaz
        if (hayvan == null || !GorebilirMi(hayvan))
            return NotFound();

        ViewData["Title"] = hayvan.Ad;
        ViewData["Degistirebilir"] = DegistirebilirMi(hayvan);
        return View(hayvan);
    }

    // GET /EvcilHayvan/Ekle
    [HttpGet]
    [Authorize(Roles = "Uye")]
    public IActionResult Ekle()
    {
        ViewData["Title"] = "Hayvan ekle";
        return View(new EvcilHayvanVM());
    }

    // POST /EvcilHayvan/Ekle
    [HttpPost]
    [Authorize(Roles = "Uye")]
    [ValidateAntiForgeryToken]
    public IActionResult Ekle(EvcilHayvanVM girdi)
    {
        ViewData["Title"] = "Hayvan ekle";
        AlanlariKontrolEt(girdi);

        if (!ModelState.IsValid)
            return View(girdi);

        var hayvan = new EvcilHayvan
        {
            Ad = girdi.Ad.Trim(),
            Tur = girdi.Tur.Trim(),
            Irk = girdi.Irk.Trim(),
            Kilo = girdi.Kilo ?? 0,
            DogumTarihi = girdi.DogumTarihi ?? DateTime.Today,
            SahipId = KullaniciId ?? ""   // sahip her zaman giriş yapan üye
        };
        _db.EvcilHayvanlar.Add(hayvan);
        _db.SaveChanges();

        TempData["Mesaj"] = $"{hayvan.Ad} eklendi.";
        return RedirectToAction(nameof(Index));
    }

    // GET /EvcilHayvan/Duzenle/3
    [HttpGet]
    public IActionResult Duzenle(int id)
    {
        var hayvan = _db.EvcilHayvanlar.Find(id);
        if (hayvan == null || !DegistirebilirMi(hayvan))
            return NotFound();

        ViewData["Title"] = "Hayvan düzenle";
        ViewData["HayvanId"] = id;

        var vm = new EvcilHayvanVM
        {
            Ad = hayvan.Ad,
            Tur = hayvan.Tur,
            Irk = hayvan.Irk,
            Kilo = hayvan.Kilo,
            DogumTarihi = hayvan.DogumTarihi
        };
        return View(vm);
    }

    // POST /EvcilHayvan/Duzenle/3
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Duzenle(int id, EvcilHayvanVM girdi)
    {
        var hayvan = _db.EvcilHayvanlar.Find(id);
        if (hayvan == null || !DegistirebilirMi(hayvan))
            return NotFound();

        ViewData["Title"] = "Hayvan düzenle";
        ViewData["HayvanId"] = id;

        AlanlariKontrolEt(girdi);

        if (!ModelState.IsValid)
            return View(girdi);

        hayvan.Ad = girdi.Ad.Trim();
        hayvan.Tur = girdi.Tur.Trim();
        hayvan.Irk = girdi.Irk.Trim();
        hayvan.Kilo = girdi.Kilo ?? hayvan.Kilo;
        hayvan.DogumTarihi = girdi.DogumTarihi ?? hayvan.DogumTarihi;
        _db.SaveChanges();

        TempData["Mesaj"] = $"{hayvan.Ad} güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    // GET /EvcilHayvan/Sil/3
    [HttpGet]
    public IActionResult Sil(int id)
    {
        var hayvan = _db.EvcilHayvanlar.Find(id);
        if (hayvan == null || !DegistirebilirMi(hayvan))
            return NotFound();

        ViewData["Title"] = "Hayvan sil";
        return View(hayvan);
    }

    // POST /EvcilHayvan/SilOnay/3
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult SilOnay(int id)
    {
        var hayvan = _db.EvcilHayvanlar.Find(id);
        if (hayvan == null || !DegistirebilirMi(hayvan))
            return NotFound();

        // Randevu geçmişi silinmesin diye randevusu olan hayvan silinemez
        if (_db.Randevular.Any(r => r.EvcilHayvanId == id))
        {
            TempData["Hata"] = $"{hayvan.Ad} için randevu kayıtları olduğundan silinemez.";
            return RedirectToAction(nameof(Index));
        }

        _db.EvcilHayvanlar.Remove(hayvan);   // aşı kayıtları da birlikte silinir
        _db.SaveChanges();

        TempData["Mesaj"] = $"{hayvan.Ad} silindi.";
        return RedirectToAction(nameof(Index));
    }

    // Ekle ve Düzenle'nin ortak iş kuralları: tür listesi ve doğum tarihi kontrolü
    private void AlanlariKontrolEt(EvcilHayvanVM girdi)
    {
        if (!string.IsNullOrEmpty(girdi.Tur) && !EvcilHayvanVM.Turler.Contains(girdi.Tur))
            ModelState.AddModelError(nameof(EvcilHayvanVM.Tur), "Listeden bir tür seçiniz.");

        if (girdi.DogumTarihi != null && girdi.DogumTarihi.Value.Date > DateTime.Today)
            ModelState.AddModelError(nameof(EvcilHayvanVM.DogumTarihi), "Doğum tarihi bugünden sonra olamaz.");
    }
}
