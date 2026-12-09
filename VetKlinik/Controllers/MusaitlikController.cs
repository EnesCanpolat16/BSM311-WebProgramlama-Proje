using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Models;
using VetKlinik.ViewModels;

namespace VetKlinik.Controllers;

// Veterinerlerin çalışma saatlerini sadece Admin yönetir
[Authorize(Roles = "Admin")]
public class MusaitlikController : Controller
{
    private readonly ApplicationDbContext _db;

    public MusaitlikController(ApplicationDbContext db)
    {
        _db = db;
    }

    // GET /Musaitlik?veterinerId=3
    public IActionResult Index(int veterinerId)
    {
        var veteriner = _db.Veterinerler
            .Include(v => v.Musaitlikler)
            .FirstOrDefault(v => v.Id == veterinerId);

        if (veteriner == null)
            return NotFound();

        ViewData["Title"] = "Çalışma saatleri";
        return View(veteriner);
    }

    // GET /Musaitlik/Ekle?veterinerId=3
    [HttpGet]
    public IActionResult Ekle(int veterinerId)
    {
        var veteriner = _db.Veterinerler.Find(veterinerId);
        if (veteriner == null)
            return NotFound();

        FormuHazirla(veteriner);
        return View(new MusaitlikVM());
    }

    // POST /Musaitlik/Ekle?veterinerId=3
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Ekle(int veterinerId, MusaitlikVM girdi)
    {
        var veteriner = _db.Veterinerler.Find(veterinerId);
        if (veteriner == null)
            return NotFound();

        FormuHazirla(veteriner);

        // İş kuralları: alanlar geçerliyse saatleri kontrol ediyoruz
        if (ModelState.IsValid)
        {
            var baslangic = TimeSpan.Parse(girdi.Baslangic!, CultureInfo.InvariantCulture);
            var bitis = TimeSpan.Parse(girdi.Bitis!, CultureInfo.InvariantCulture);
            var gun = (DayOfWeek)girdi.Gun!.Value;

            if (bitis <= baslangic)
            {
                ModelState.AddModelError(nameof(MusaitlikVM.Bitis), "Bitiş saati başlangıç saatinden sonra olmalıdır.");
            }
            else
            {
                // Aynı günün diğer aralıklarıyla çakışıyor mu?
                var ayniGun = _db.Musaitlikler
                    .Where(m => m.VeterinerId == veterinerId && m.Gun == gun)
                    .ToList();

                if (ayniGun.Any(m => baslangic < m.BitisSaati && m.BaslangicSaati < bitis))
                    ModelState.AddModelError("", "Bu gün için girilmiş başka bir saat aralığıyla çakışıyor.");
            }

            if (ModelState.IsValid)
            {
                _db.Musaitlikler.Add(new Musaitlik
                {
                    VeterinerId = veterinerId,
                    Gun = gun,
                    BaslangicSaati = baslangic,
                    BitisSaati = bitis
                });
                _db.SaveChanges();

                TempData["Mesaj"] = $"{Gosterim.GunAdi(gun)} {Gosterim.Saat(baslangic)}-{Gosterim.Saat(bitis)} eklendi.";
                return RedirectToAction(nameof(Index), new { veterinerId });
            }
        }

        return View(girdi);
    }

    // POST /Musaitlik/Sil/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Sil(int id)
    {
        var musaitlik = _db.Musaitlikler.Find(id);
        if (musaitlik == null)
            return NotFound();

        var veterinerId = musaitlik.VeterinerId;
        _db.Musaitlikler.Remove(musaitlik);
        _db.SaveChanges();

        TempData["Mesaj"] = "Saat aralığı silindi.";
        return RedirectToAction(nameof(Index), new { veterinerId });
    }

    // Formun başlığı ve gün listesi için gerekenler
    private void FormuHazirla(Veteriner veteriner)
    {
        ViewData["Title"] = "Saat aralığı ekle";
        ViewData["VeterinerId"] = veteriner.Id;
        ViewData["VeterinerAd"] = veteriner.AdSoyad;

        // Pazartesi'den Pazar'a doğru sırala (DayOfWeek: Pazar = 0)
        ViewData["Gunler"] = Enumerable.Range(1, 7)
            .Select(i => (DayOfWeek)(i % 7))
            .Select(g => new SelectListItem(Gosterim.GunAdi(g), ((int)g).ToString()))
            .ToList();
    }
}
