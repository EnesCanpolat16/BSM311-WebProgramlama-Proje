namespace VetKlinik.Models;

// Veterinerin haftalık çalışma saati (örn: Pazartesi 09:00-17:00)
public class Musaitlik
{
    public int Id { get; set; }
    public int VeterinerId { get; set; }
    public Veteriner? Veteriner { get; set; }

    public DayOfWeek Gun { get; set; }
    public TimeSpan BaslangicSaati { get; set; }
    public TimeSpan BitisSaati { get; set; }
}
