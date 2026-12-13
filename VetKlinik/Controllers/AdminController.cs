using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Data;
using VetKlinik.Models;
using VetKlinik.ViewModels;

namespace VetKlinik.Controllers;

// Sadece Admin girebilir
[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly ApplicationDbContext _db;

    public AdminController(ApplicationDbContext db)
    {
        _db = db;
    }

    // GET /Admin
    public IActionResult Index()
    {
        ViewData["Title"] = "Admin paneli";

        var ozet = new AdminOzetVM
        {
            HizmetSayisi = _db.Hizmetler.Count(),
            VeterinerSayisi = _db.Veterinerler.Count(),
            HayvanSayisi = _db.EvcilHayvanlar.Count(),
            BekleyenRandevuSayisi = _db.Randevular.Count(r => r.Durum == RandevuDurumu.Bekliyor)
        };
        return View(ozet);
    }
}
