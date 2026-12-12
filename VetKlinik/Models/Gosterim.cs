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

    // Doğum tarihinden "2 yaş 3 ay" gibi yazı üretir
    public static string Yas(DateTime dogum)
    {
        var bugun = DateTime.Today;
        int yil = bugun.Year - dogum.Year;
        int ay = bugun.Month - dogum.Month;
        if (bugun.Day < dogum.Day)
            ay--;
        if (ay < 0)
        {
            yil--;
            ay += 12;
        }

        if (yil <= 0)
            return ay + " aylık";
        return ay == 0 ? yil + " yaş" : yil + " yaş " + ay + " ay";
    }

    public static string DurumAdi(RandevuDurumu durum)
    {
        switch (durum)
        {
            case RandevuDurumu.Bekliyor: return "Onay bekliyor";
            case RandevuDurumu.Onaylandi: return "Onaylandı";
            case RandevuDurumu.Reddedildi: return "Reddedildi";
            default: return "Tamamlandı";
        }
    }

    // Bootstrap rozet rengi
    public static string DurumRengi(RandevuDurumu durum)
    {
        switch (durum)
        {
            case RandevuDurumu.Bekliyor: return "bg-warning text-dark";
            case RandevuDurumu.Onaylandi: return "bg-success";
            case RandevuDurumu.Reddedildi: return "bg-danger";
            default: return "bg-secondary";
        }
    }
}
