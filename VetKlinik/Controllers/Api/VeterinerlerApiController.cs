using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Dtos;
using VetKlinik.Services;

namespace VetKlinik.Controllers.Api;

[ApiController]
[Route("api/veterinerler")]
public class VeterinerlerApiController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    private readonly RandevuServisi _servis;

    public VeterinerlerApiController(ApplicationDbContext db, RandevuServisi servis)
    {
        _db = db;
        _servis = servis;
    }

    // GET /api/veterinerler  -> tüm veterinerler
    [HttpGet]
    public ActionResult<List<VeterinerDto>> Hepsi()
    {
        var liste = _db.Veterinerler
            .Include(v => v.Hizmetler)
            .OrderBy(v => v.AdSoyad)
            .Select(v => new VeterinerDto
            {
                Id = v.Id,
                AdSoyad = v.AdSoyad,
                Uzmanlik = v.Uzmanlik,
                Hizmetler = v.Hizmetler.Select(h => h.Ad).ToList()
            })
            .ToList();

        return Ok(liste);
    }

    // GET /api/veterinerler/uygun?hizmetId=1&tarih=2026-12-16
    // Seçilen tarihte o hizmeti veren ve boş saati olan veterinerler
    [HttpGet("uygun")]
    public ActionResult<List<UygunVeterinerDto>> Uygun(int hizmetId, DateTime tarih)
    {
        if (!_db.Hizmetler.Any(h => h.Id == hizmetId))
            return NotFound("Hizmet bulunamadı.");

        var sonuc = _servis.UygunVeterinerler(hizmetId, tarih)
            .Select(x => new UygunVeterinerDto
            {
                Id = x.veteriner.Id,
                AdSoyad = x.veteriner.AdSoyad,
                Saatler = x.saatler.Select(s => s.ToString("HH:mm")).ToList()
            })
            .ToList();

        return Ok(sonuc);
    }
}
