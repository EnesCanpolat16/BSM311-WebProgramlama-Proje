using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Models;
using VetKlinik.ViewModels;

namespace VetKlinik.Controllers;

// Aşı kaydını sadece Admin ve Veteriner yönetir.
// Üye kendi hayvanının aşılarını hayvanın Detay sayfasında görür.
[Authorize(Roles = "Admin,Veteriner")]
public class AsiController : Controller
{
    private readonly ApplicationDbContext _db;

    public AsiController(ApplicationDbContext db)
    {
        _db = db;
    }

    // GET /Asi/Ekle?hayvanId=3
    [HttpGet]
    public IActionResult Ekle(int hayvanId)
    {
        var hayvan = _db.EvcilHayvanlar.Find(hayvanId);
        if (hayvan == null)
            return NotFound();

        ViewData["Title"] = "Aşı ekle";
        ViewData["HayvanId"] = hayvanId;
        ViewData["HayvanAdi"] = hayvan.Ad;
        return View(new AsiVM());
    }

    // POST /Asi/Ekle?hayvanId=3
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Ekle(int hayvanId, AsiVM girdi)
    {
        var hayvan = _db.EvcilHayvanlar.Find(hayvanId);
        if (hayvan == null)
            return NotFound();

        ViewData["Title"] = "Aşı ekle";
        ViewData["HayvanId"] = hayvanId;
        ViewData["HayvanAdi"] = hayvan.Ad;

        TarihleriKontrolEt(girdi);

        if (!ModelState.IsValid)
            return View(girdi);

        var asi = new AsiKaydi
        {
            EvcilHayvanId = hayvanId,
            AsiAdi = girdi.AsiAdi.Trim(),
            YapilmaTarihi = girdi.YapilmaTarihi ?? DateTime.Today,
            SonrakiDozTarihi = girdi.SonrakiDozTarihi
        };
        _db.AsiKayitlari.Add(asi);
        _db.SaveChanges();

        TempData["Mesaj"] = $"{asi.AsiAdi} aşısı eklendi.";
        return RedirectToAction("Detay", "EvcilHayvan", new { id = hayvanId });
    }

    // GET /Asi/Duzenle/5
    [HttpGet]
    public IActionResult Duzenle(int id)
    {
        var asi = _db.AsiKayitlari.Include(a => a.EvcilHayvan).FirstOrDefault(a => a.Id == id);
        if (asi == null)
            return NotFound();

        ViewData["Title"] = "Aşı düzenle";
        ViewData["AsiId"] = id;
        ViewData["HayvanId"] = asi.EvcilHayvanId;
        ViewData["HayvanAdi"] = asi.EvcilHayvan!.Ad;

        var vm = new AsiVM
        {
            AsiAdi = asi.AsiAdi,
            YapilmaTarihi = asi.YapilmaTarihi,
            SonrakiDozTarihi = asi.SonrakiDozTarihi
        };
        return View(vm);
    }

    // POST /Asi/Duzenle/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Duzenle(int id, AsiVM girdi)
    {
        var asi = _db.AsiKayitlari.Include(a => a.EvcilHayvan).FirstOrDefault(a => a.Id == id);
        if (asi == null)
            return NotFound();

        ViewData["Title"] = "Aşı düzenle";
        ViewData["AsiId"] = id;
        ViewData["HayvanId"] = asi.EvcilHayvanId;
        ViewData["HayvanAdi"] = asi.EvcilHayvan!.Ad;

        TarihleriKontrolEt(girdi);

        if (!ModelState.IsValid)
            return View(girdi);

        asi.AsiAdi = girdi.AsiAdi.Trim();
        asi.YapilmaTarihi = girdi.YapilmaTarihi ?? asi.YapilmaTarihi;
        asi.SonrakiDozTarihi = girdi.SonrakiDozTarihi;
        _db.SaveChanges();

        TempData["Mesaj"] = $"{asi.AsiAdi} aşısı güncellendi.";
        return RedirectToAction("Detay", "EvcilHayvan", new { id = asi.EvcilHayvanId });
    }

    // GET /Asi/Sil/5
    [HttpGet]
    public IActionResult Sil(int id)
    {
        var asi = _db.AsiKayitlari.Include(a => a.EvcilHayvan).FirstOrDefault(a => a.Id == id);
        if (asi == null)
            return NotFound();

        ViewData["Title"] = "Aşı sil";
        return View(asi);
    }

    // POST /Asi/SilOnay/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult SilOnay(int id)
    {
        var asi = _db.AsiKayitlari.Find(id);
        if (asi == null)
            return NotFound();

        var hayvanId = asi.EvcilHayvanId;
        _db.AsiKayitlari.Remove(asi);
        _db.SaveChanges();

        TempData["Mesaj"] = $"{asi.AsiAdi} aşısı silindi.";
        return RedirectToAction("Detay", "EvcilHayvan", new { id = hayvanId });
    }

    // Ekle ve Düzenle'nin ortak tarih kontrolleri
    private void TarihleriKontrolEt(AsiVM girdi)
    {
        if (girdi.YapilmaTarihi != null && girdi.YapilmaTarihi.Value.Date > DateTime.Today)
            ModelState.AddModelError(nameof(AsiVM.YapilmaTarihi), "Yapıldığı tarih bugünden sonra olamaz.");

        if (girdi.YapilmaTarihi != null && girdi.SonrakiDozTarihi != null
            && girdi.SonrakiDozTarihi.Value.Date <= girdi.YapilmaTarihi.Value.Date)
            ModelState.AddModelError(nameof(AsiVM.SonrakiDozTarihi), "Sonraki doz tarihi yapıldığı tarihten sonra olmalıdır.");
    }
}
