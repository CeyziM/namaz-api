namespace NamazVaktim;

public class PrayerApiResponse
{
    public PrayerData data { get; set; }
}

public class PrayerData
{
    public PrayerTimings timings { get; set; }
}

public class PrayerTimings
{
    public string Fajr { get; set; }
    public string Sunrise { get; set; }
    public string Dhuhr { get; set; }
    public string Asr { get; set; }
    public string Maghrib { get; set; }
    public string Isha { get; set; }
}