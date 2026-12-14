using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Data;
using VetKlinik.Dtos;
using VetKlinik.Models;
using VetKlinik.Services;

namespace VetKlinik.Controllers.Api;

[ApiController]
[Route("api/randevular")]
[Authorize(Roles = "Uye")]
public class RandevularApiController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    private readonly RandevuServisi _servis;

    public RandevularApiController(ApplicationDbContext db, RandevuServisi servis)
    {
        _db = db;
        _servis = servis;
    }

    private string? KullaniciId => User.FindFirstValue(ClaimTypes.NameIdentifier);

    // POST /api/randevular  -> yeni randevu (Bekliyor durumunda)
    [HttpPost]
    public ActionResult<RandevuDto> Olustur(RandevuOlusturDto girdi)
    {
        // Hayvan giriş yapan üyenin olmalı
        if (!_db.EvcilHayvanlar.Any(h => h.Id == girdi.EvcilHayvanId && h.SahipId == KullaniciId))
            return NotFound("Hayvan bulunamadı.");

        var (randevu, hata) = _servis.Olustur(girdi.EvcilHayvanId, girdi.HizmetId, girdi.VeterinerId, girdi.Zaman);
        if (hata != null)
            return BadRequest(hata);

        // Cevap için ilişkili verileri yükle
        var tam = _servis.Bul(randevu!.Id)!;
        var dto = new RandevuDto
        {
            Id = tam.Id,
            Hayvan = tam.EvcilHayvan!.Ad,
            Hizmet = tam.Hizmet!.Ad,
            Veteriner = tam.Veteriner!.AdSoyad,
            BaslangicZamani = tam.BaslangicZamani,
            SureDakika = tam.SureDakika,
            Ucret = tam.Ucret,
            Durum = Gosterim.DurumAdi(tam.Durum)
        };

        // 201 Created + oluşturulan kaydın adresi (Location başlığı)
        return Created($"/api/randevular/{dto.Id}", dto);
    }
}
