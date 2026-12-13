using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Models;
using VetKlinik.Services;
using VetKlinik.ViewModels;

namespace VetKlinik.Controllers;

// Randevu listesini herkes görür ama kim hangisini görür role göre değişir:
//   Üye:       kendi hayvanlarının randevuları
//   Veteriner: kendisine alınan randevular
//   Admin:     hepsi
[Authorize]
public class RandevuController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly RandevuServisi _servis;

    public RandevuController(ApplicationDbContext db, RandevuServisi servis)
    {
        _db = db;
        _servis = servis;
    }

    // Giriş yapan kullanıcının id'si
    private string? KullaniciId => User.FindFirstValue(ClaimTypes.NameIdentifier);

    // GET /Randevu
    public IActionResult Index()
    {
        ViewData["Title"] = "Randevular";

        List<Randevu> randevular;
        if (User.IsInRole("Admin"))
        {
            randevular = _servis.Liste();
        }
        else if (User.IsInRole("Veteriner"))
        {
            var veteriner = _db.Veterinerler.FirstOrDefault(v => v.KullaniciId == KullaniciId);
            randevular = veteriner == null ? new List<Randevu>() : _servis.Liste(veterinerId: veteriner.Id);
        }
        else
        {
            randevular = _servis.Liste(sahipId: KullaniciId);
        }

        // Admin ve veterinere hayvanın sahibinin e-postası da gösterilecek
        ViewData["Sahipler"] = User.IsInRole("Uye")
            ? new Dictionary<string, string>()
            : _db.Users.ToDictionary(u => u.Id, u => u.Email ?? "");

        return View(randevular);
    }

    // GET /Randevu/Al
    [HttpGet]
    [Authorize(Roles = "Uye")]
    public IActionResult Al()
    {
        FormuHazirla();
        return View(new RandevuVM());
    }

    // POST /Randevu/Al
    [HttpPost]
    [Authorize(Roles = "Uye")]
    [ValidateAntiForgeryToken]
    public IActionResult Al(RandevuVM girdi)
    {
        FormuHazirla();

        // Hayvan giriş yapan üyenin olmalı, formdaki id elle değiştirilse de başkasının hayvanı seçilemez
        if (girdi.EvcilHayvanId != null &&
            !_db.EvcilHayvanlar.Any(h => h.Id == girdi.EvcilHayvanId && h.SahipId == KullaniciId))
        {
            ModelState.AddModelError(nameof(RandevuVM.EvcilHayvanId), "Listeden kendi hayvanınızı seçiniz.");
        }

        if (ModelState.IsValid)
        {
            var (_, hata) = _servis.Olustur(girdi.EvcilHayvanId!.Value, girdi.HizmetId!.Value,
                girdi.VeterinerId!.Value, girdi.Zaman!.Value);

            if (hata != null)
            {
                ModelState.AddModelError("", hata);
            }
            else
            {
                TempData["Mesaj"] = "Randevu talebiniz alındı, onay bekliyor.";
                return RedirectToAction(nameof(Index));
            }
        }

        return View(girdi);
    }

    // GET /Randevu/Detay/5
    public IActionResult Detay(int id)
    {
        var randevu = YetkiliRandevuBul(id);
        if (randevu == null)
            return NotFound();

        ViewData["Title"] = "Randevu detayı";
        return View(randevu);
    }

    // POST /Randevu/Tamamla/5
    [HttpPost]
    [Authorize(Roles = "Admin,Veteriner")]
    [ValidateAntiForgeryToken]
    public IActionResult Tamamla(int id)
    {
        var randevu = YetkiliRandevuBul(id);
        if (randevu == null)
            return NotFound();

        var hata = _servis.Tamamla(randevu);
        if (hata != null)
            TempData["Hata"] = hata;
        else
            TempData["Mesaj"] = "Randevu tamamlandı, muayene notu yazabilirsiniz.";

        return RedirectToAction(nameof(Index));
    }

    // GET /Randevu/MuayeneNotu/5
    [HttpGet]
    [Authorize(Roles = "Veteriner")]
    public IActionResult MuayeneNotu(int id)
    {
        var randevu = YetkiliRandevuBul(id);
        if (randevu == null)
            return NotFound();

        if (randevu.Durum != RandevuDurumu.Tamamlandi)
        {
            TempData["Hata"] = "Muayene notu sadece tamamlanan randevulara yazılabilir.";
            return RedirectToAction(nameof(Index));
        }

        ViewData["Title"] = "Muayene notu";
        ViewData["Randevu"] = randevu;
        return View(new MuayeneNotuVM { Metin = randevu.MuayeneNotu ?? "" });
    }

    // POST /Randevu/MuayeneNotu/5
    [HttpPost]
    [Authorize(Roles = "Veteriner")]
    [ValidateAntiForgeryToken]
    public IActionResult MuayeneNotu(int id, MuayeneNotuVM girdi)
    {
        var randevu = YetkiliRandevuBul(id);
        if (randevu == null)
            return NotFound();

        if (ModelState.IsValid)
        {
            var hata = _servis.NotKaydet(randevu, girdi.Metin);
            if (hata == null)
            {
                TempData["Mesaj"] = "Muayene notu kaydedildi.";
                return RedirectToAction(nameof(Detay), new { id });
            }
            ModelState.AddModelError("", hata);
        }

        ViewData["Title"] = "Muayene notu";
        ViewData["Randevu"] = randevu;
        return View(girdi);
    }

    // POST /Randevu/Onayla/5
    [HttpPost]
    [Authorize(Roles = "Admin,Veteriner")]
    [ValidateAntiForgeryToken]
    public IActionResult Onayla(int id)
    {
        var randevu = YetkiliRandevuBul(id);
        if (randevu == null)
            return NotFound();

        var hata = _servis.Onayla(randevu);
        if (hata != null)
            TempData["Hata"] = hata;
        else
            TempData["Mesaj"] = "Randevu onaylandı.";

        return RedirectToAction(nameof(Index));
    }

    // POST /Randevu/Reddet/5
    [HttpPost]
    [Authorize(Roles = "Admin,Veteriner")]
    [ValidateAntiForgeryToken]
    public IActionResult Reddet(int id)
    {
        var randevu = YetkiliRandevuBul(id);
        if (randevu == null)
            return NotFound();

        var hata = _servis.Reddet(randevu);
        if (hata != null)
            TempData["Hata"] = hata;
        else
            TempData["Mesaj"] = "Randevu reddedildi.";

        return RedirectToAction(nameof(Index));
    }

    // Admin her randevuyu, veteriner kendisine alınanı, üye kendi hayvanının randevusunu görebilir.
    // Yetkisi yoksa null döner, çağıran 404 verir.
    private Randevu? YetkiliRandevuBul(int id)
    {
        if (User.IsInRole("Admin"))
            return _servis.Bul(id);

        if (User.IsInRole("Veteriner"))
        {
            var veteriner = _db.Veterinerler.FirstOrDefault(v => v.KullaniciId == KullaniciId);
            if (veteriner == null)
                return null;

            return _servis.Bul(id, veterinerId: veteriner.Id);
        }

        return _servis.Bul(id, sahipId: KullaniciId);
    }

    // Form açılırken listeleri doldurur
    private void FormuHazirla()
    {
        ViewData["Title"] = "Randevu al";

        var hayvanlar = _db.EvcilHayvanlar.Where(h => h.SahipId == KullaniciId).OrderBy(h => h.Ad).ToList();
        ViewData["Hayvanlar"] = hayvanlar
            .Select(h => new SelectListItem(h.Ad + " (" + h.Tur + ")", h.Id.ToString()))
            .ToList();

        var hizmetler = _db.Hizmetler.OrderBy(h => h.Ad).ToList();
        ViewData["Hizmetler"] = hizmetler
            .Select(h => new SelectListItem($"{h.Ad} ({h.SureDakika} dk, {h.Ucret:N2} TL)", h.Id.ToString()))
            .ToList();

        // Hangi veterinerin hangi hizmeti verdiği yazıda görünsün
        var veterinerler = _db.Veterinerler.Include(v => v.Hizmetler).OrderBy(v => v.AdSoyad).ToList();
        ViewData["Veterinerler"] = veterinerler
            .Select(v => new SelectListItem(v.AdSoyad + " - " + string.Join(", ", v.Hizmetler.Select(h => h.Ad)), v.Id.ToString()))
            .ToList();
    }
}
