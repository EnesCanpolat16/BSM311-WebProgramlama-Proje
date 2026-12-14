using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Dtos;
using VetKlinik.Services;

namespace VetKlinik.Controllers.Api;

[ApiController]
[Route("api/raporlar")]
[Authorize(Roles = "Admin")]
public class RaporlarApiController : ControllerBase
{
    private readonly RandevuServisi _servis;

    public RaporlarApiController(RandevuServisi servis)
    {
        _servis = servis;
    }

    // GET /api/raporlar/hizmet-ozeti  -> hizmet türüne göre randevu sayısı ve ciro
    [HttpGet("hizmet-ozeti")]
    public ActionResult<List<HizmetOzetiDto>> HizmetOzeti()
    {
        var sonuc = _servis.HizmetOzeti()
            .Select(x => new HizmetOzetiDto
            {
                HizmetAdi = x.hizmetAdi,
                RandevuSayisi = x.randevuSayisi,
                Ciro = x.ciro
            })
            .ToList();

        return Ok(sonuc);
    }
}
