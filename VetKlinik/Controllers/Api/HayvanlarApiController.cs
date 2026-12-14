using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Data;
using VetKlinik.Dtos;
using VetKlinik.Services;

namespace VetKlinik.Controllers.Api;

[ApiController]
[Route("api/hayvanlar")]
[Authorize]
public class HayvanlarApiController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    private readonly AsiServisi _asiServisi;

    public HayvanlarApiController(ApplicationDbContext db, AsiServisi asiServisi)
    {
        _db = db;
        _asiServisi = asiServisi;
    }

    private string? KullaniciId => User.FindFirstValue(ClaimTypes.NameIdentifier);

    // GET /api/hayvanlar/3/asilar  -> hayvanın aşı geçmişi ve yaklaşan dozları
    [HttpGet("{id}/asilar")]
    public ActionResult<AsiTakvimiDto> Asilar(int id)
    {
        var hayvan = _db.EvcilHayvanlar.Find(id);
        if (hayvan == null)
            return NotFound();

        // Üye sadece kendi hayvanını görebilir; başkasınınki için de 404
        var yetkili = hayvan.SahipId == KullaniciId || User.IsInRole("Admin") || User.IsInRole("Veteriner");
        if (!yetkili)
            return NotFound();

        var dto = new AsiTakvimiDto
        {
            HayvanAdi = hayvan.Ad,
            Asilar = _asiServisi.Liste(id).Select(a => new AsiDto
            {
                AsiAdi = a.AsiAdi,
                YapilmaTarihi = a.YapilmaTarihi,
                SonrakiDozTarihi = a.SonrakiDozTarihi
            }).ToList(),
            YaklasanDozlar = _asiServisi.YaklasanDozlar(id).Select(a => new AsiDto
            {
                AsiAdi = a.AsiAdi,
                YapilmaTarihi = a.YapilmaTarihi,
                SonrakiDozTarihi = a.SonrakiDozTarihi
            }).ToList()
        };

        return Ok(dto);
    }
}
