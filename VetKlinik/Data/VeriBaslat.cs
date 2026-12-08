using Microsoft.AspNetCore.Identity;

namespace VetKlinik.Data;

// Uygulama ilk açıldığında rolleri ve admin hesabını oluşturur
public static class VeriBaslat
{
    public static async Task RolleriVeAdminiEkle(IServiceProvider servisler)
    {
        var rolYoneticisi = servisler.GetRequiredService<RoleManager<IdentityRole>>();
        var kullaniciYoneticisi = servisler.GetRequiredService<UserManager<IdentityUser>>();

        // Rol yoksa oluştur
        string[] roller = { "Admin", "Veteriner", "Uye" };
        foreach (var rol in roller)
        {
            if (!await rolYoneticisi.RoleExistsAsync(rol))
            {
                await rolYoneticisi.CreateAsync(new IdentityRole(rol));
            }
        }

        // Ödevde istenen admin hesabı: öğrenci numarası + @sakarya.edu.tr, şifre: sau
        string adminEposta = "G231210050@sakarya.edu.tr";
        var admin = await kullaniciYoneticisi.FindByEmailAsync(adminEposta);
        if (admin == null)
        {
            admin = new IdentityUser
            {
                UserName = adminEposta,
                Email = adminEposta,
                EmailConfirmed = true
            };

            var sonuc = await kullaniciYoneticisi.CreateAsync(admin, "sau");
            if (sonuc.Succeeded)
            {
                await kullaniciYoneticisi.AddToRoleAsync(admin, "Admin");
            }
        }
    }
}
