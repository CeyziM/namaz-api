namespace NamazVaktim;

public class PrayerTime
{
    public string Name { get; set; }
    public string Time { get; set; }
    public string Key { get; set; }

    public bool IsActive { get; set; }
    public bool IsCurrent { get; set; }
}