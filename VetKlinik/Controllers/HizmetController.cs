using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Models;
using VetKlinik.ViewModels;

namespace VetKlinik.Controllers;

// Hizmetleri herkes görebilir, ekleme / düzenleme / silme sadece Admin yapabilir
[Authorize(Roles = "Admin")]
public class HizmetController : Controller
{
    private readonly ApplicationDbContext _db;

    public HizmetController(ApplicationDbContext db)
    {
        _db = db;
    }

    // GET /Hizmet
    [AllowAnonymous]
    public IActionResult Index()
    {
        ViewData["Title"] = "Hizmetler";
        var hizmetler = _db.Hizmetler.OrderBy(h => h.Ad).ToList();
        return View(hizmetler);
    }

    // GET /Hizmet/Detay/3
    [AllowAnonymous]
    public IActionResult Detay(int id)
    {
        // Include: hizmeti verecek veterinerler de gelsin
        var hizmet = _db.Hizmetler
            .Include(h => h.Veterinerler)
            .FirstOrDefault(h => h.Id == id);

        if (hizmet == null)
            return NotFound();

        ViewData["Title"] = hizmet.Ad;
        return View(hizmet);
    }

    // GET /Hizmet/Ekle
    [HttpGet]
    public IActionResult Ekle()
    {
        ViewData["Title"] = "Hizmet ekle";
        return View(new HizmetVM());
    }

    // POST /Hizmet/Ekle
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Ekle(HizmetVM girdi)
    {
        ViewData["Title"] = "Hizmet ekle";

        // İş kuralı: aynı adda iki hizmet olmasın
        var ad = girdi.Ad?.Trim();
        if (AdVarMi(ad, 0))
            ModelState.AddModelError(nameof(HizmetVM.Ad), "Bu adda bir hizmet zaten var.");

        if (!ModelState.IsValid)
            return View(girdi);

        var hizmet = new Hizmet
        {
            Ad = ad ?? "",
            SureDakika = girdi.SureDakika ?? 0,
            Ucret = girdi.Ucret ?? 0,
            Aciklama = girdi.Aciklama
        };
        _db.Hizmetler.Add(hizmet);
        _db.SaveChanges();

        TempData["Mesaj"] = $"\"{hizmet.Ad}\" eklendi.";
        return RedirectToAction(nameof(Index));
    }

    // GET /Hizmet/Duzenle/3
    [HttpGet]
    public IActionResult Duzenle(int id)
    {
        var hizmet = _db.Hizmetler.Find(id);
        if (hizmet == null)
            return NotFound();

        ViewData["Title"] = "Hizmet düzenle";
        ViewData["HizmetId"] = id;

        var vm = new HizmetVM
        {
            Ad = hizmet.Ad,
            SureDakika = hizmet.SureDakika,
            Ucret = hizmet.Ucret,
            Aciklama = hizmet.Aciklama
        };
        return View(vm);
    }

    // POST /Hizmet/Duzenle/3
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Duzenle(int id, HizmetVM girdi)
    {
        var hizmet = _db.Hizmetler.Find(id);
        if (hizmet == null)
            return NotFound();

        ViewData["Title"] = "Hizmet düzenle";
        ViewData["HizmetId"] = id;

        // Kendisi hariç aynı adda başka hizmet var mı?
        var ad = girdi.Ad?.Trim();
        if (AdVarMi(ad, id))
            ModelState.AddModelError(nameof(HizmetVM.Ad), "Bu adda bir hizmet zaten var.");

        if (!ModelState.IsValid)
            return View(girdi);

        hizmet.Ad = ad ?? "";
        hizmet.SureDakika = girdi.SureDakika ?? 0;
        hizmet.Ucret = girdi.Ucret ?? 0;
        hizmet.Aciklama = girdi.Aciklama;
        _db.SaveChanges();

        TempData["Mesaj"] = $"\"{hizmet.Ad}\" güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    // GET /Hizmet/Sil/3 → "emin misiniz?" sayfası
    [HttpGet]
    public IActionResult Sil(int id)
    {
        var hizmet = _db.Hizmetler.Find(id);
        if (hizmet == null)
            return NotFound();

        ViewData["Title"] = "Hizmet sil";
        return View(hizmet);
    }

    // POST /Hizmet/SilOnay/3
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult SilOnay(int id)
    {
        var hizmet = _db.Hizmetler.Find(id);
        if (hizmet == null)
            return NotFound();

        // Randevusu olan hizmet silinirse randevular da silinirdi, buna izin vermiyoruz
        if (_db.Randevular.Any(r => r.HizmetId == id))
        {
            TempData["Hata"] = $"\"{hizmet.Ad}\" için randevu kayıtları olduğundan silinemez.";
            return RedirectToAction(nameof(Index));
        }

        _db.Hizmetler.Remove(hizmet);
        _db.SaveChanges();

        TempData["Mesaj"] = $"\"{hizmet.Ad}\" silindi.";
        return RedirectToAction(nameof(Index));
    }

    // Aynı adda hizmet var mı? Büyük/küçük harf fark etmez (Muayene = muayene).
    // haricId: düzenlerken kendisini saymamak için (eklerken 0 veriyoruz).
    // Karşılaştırmayı C# tarafında yapıyoruz, çünkü SQLite Türkçe harfleri küçültemiyor.
    private bool AdVarMi(string? ad, int haricId)
    {
        var adlar = _db.Hizmetler
            .Where(h => h.Id != haricId)
            .Select(h => h.Ad)
            .ToList();

        return adlar.Any(a => string.Equals(a, ad, StringComparison.CurrentCultureIgnoreCase));
    }
}
