using System.Collections.ObjectModel;
using System.Text.Json;
using Microsoft.Maui.Devices.Sensors;

namespace NamazVaktim;

public partial class MainPage : ContentPage
{
    public ObservableCollection<PrayerTime> Prayers { get; set; }

    string currentCity = "Antalya";

    public MainPage()
    {
        InitializeComponent();

        Prayers = new ObservableCollection<PrayerTime>();

        PrayerList.ItemsSource = Prayers;

        lblDate.Text = DateTime.Now.ToString("dd MMMM yyyy");

        _ = LoadData();
    }

    async Task LoadData()
    {
        await GetLocation();
        await LoadPrayerTimes();
    }

    async Task GetLocation()
    {
        try
        {
            var status =
                await Permissions.RequestAsync<Permissions.LocationWhenInUse>();

            if (status != PermissionStatus.Granted)
            {
                lblLocation.Text = "📍 Konum izni verilmedi";
                return;
            }

            var location =
                await Geolocation.GetLocationAsync(
                    new GeolocationRequest(GeolocationAccuracy.Medium));

            if (location != null)
            {
                var placemarks =
                    await Geocoding.GetPlacemarksAsync(
                        location.Latitude,
                        location.Longitude);

                var place = placemarks?.FirstOrDefault();

                if (place != null)
                {
                    currentCity = place.Locality ?? "Antalya";

                    string district = place.SubLocality ?? "";

                    lblLocation.Text =
                        $"📍 {currentCity} / {district}";
                }
            }
        }
        catch
        {
            lblLocation.Text = "📍 Konum alınamadı";
        }
    }

    async void OnRefreshLocation(object sender, EventArgs e)
    {
        await LoadData();
    }

    void SaveSwitchState(string key, bool value)
    {
        Preferences.Set(key, value);
    }

    bool LoadSwitchState(string key)
    {
        return Preferences.Get(key, false);
    }

    void OnSwitchChanged(object sender, ToggledEventArgs e)
    {
        if (sender is Switch sw &&
            sw.BindingContext is PrayerTime item)
        {
            SaveSwitchState(item.Key, e.Value);
        }
    }

    async Task LoadPrayerTimes()
    {
        try
        {
            using HttpClient client = new();

            string url =
                $"https://api.aladhan.com/v1/timingsByCity?city={currentCity}&country=Turkey&method=13";

            var json = await client.GetStringAsync(url);

            var result =
                JsonSerializer.Deserialize<PrayerApiResponse>(json);

            var timings = result.data.timings;

            var list = new List<PrayerTime>
            {
                new PrayerTime
                {
                    Name="İmsak",
                    Time=timings.Fajr.Substring(0,5),
                    Key="imsak",
                    IsActive=LoadSwitchState("imsak")
                },

                new PrayerTime
                {
                    Name="Güneş",
                    Time=timings.Sunrise.Substring(0,5),
                    Key="gunes",
                    IsActive=LoadSwitchState("gunes")
                },

                new PrayerTime
                {
                    Name="Öğle",
                    Time=timings.Dhuhr.Substring(0,5),
                    Key="ogle",
                    IsActive=LoadSwitchState("ogle")
                },

                new PrayerTime
                {
                    Name="İkindi",
                    Time=timings.Asr.Substring(0,5),
                    Key="ikindi",
                    IsActive=LoadSwitchState("ikindi")
                },

                new PrayerTime
                {
                    Name="Akşam",
                    Time=timings.Maghrib.Substring(0,5),
                    Key="aksam",
                    IsActive=LoadSwitchState("aksam")
                },

                new PrayerTime
                {
                    Name="Yatsı",
                    Time=timings.Isha.Substring(0,5),
                    Key="yatsi",
                    IsActive=LoadSwitchState("yatsi")
                }
            };

            var now = DateTime.Now.TimeOfDay;

            for (int i = 0; i < list.Count; i++)
            {
                var current =
                    TimeSpan.Parse(list[i].Time);

                if (i < list.Count - 1)
                {
                    var next =
                        TimeSpan.Parse(list[i + 1].Time);

                    if (now >= current && now < next)
                        list[i].IsCurrent = true;
                }
                else
                {
                    if (now >= current)
                        list[i].IsCurrent = true;
                }
            }

            Prayers.Clear();

            foreach (var item in list)
                Prayers.Add(item);
        }
        catch (Exception ex)
        {
            await DisplayAlert("HATA", ex.Message, "Tamam");
        }
    }
}