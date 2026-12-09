namespace VetKlinik.Models;

// Ekranda göstermek için küçük yardımcılar (gün adı, saat biçimi)
public static class Gosterim
{
    private static readonly string[] GunAdlari =
        { "Pazar", "Pazartesi", "Salı", "Çarşamba", "Perşembe", "Cuma", "Cumartesi" };

    // DayOfWeek İngilizce gelir, Türkçesini buradan alıyoruz
    public static string GunAdi(DayOfWeek gun)
    {
        return GunAdlari[(int)gun];
    }

    // Haftayı Pazartesi'den başlatmak için sıra numarası (Pazar en sona)
    public static int GunSirasi(DayOfWeek gun)
    {
        return gun == DayOfWeek.Sunday ? 7 : (int)gun;
    }

    public static string Saat(TimeSpan saat)
    {
        return saat.ToString("hh\\:mm");
    }
}
