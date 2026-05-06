using Microsoft.Extensions.DependencyInjection;

namespace NamazVaktim
{
    public partial class App : Application
    {
        public class PrayerTime
        {
            public string Name { get; set; }
            public string Time { get; set; }
            public bool IsActive { get; set; }
            public string Color { get; set; }
        }

        public class PrayerApiResponse
        {
            public Data data { get; set; }

            public class Data
            {
                public Timings timings { get; set; }
            }

            public class Timings
            {
                public string Fajr { get; set; }
                public string Sunrise { get; set; }
                public string Dhuhr { get; set; }
                public string Asr { get; set; }
                public string Maghrib { get; set; }
                public string Isha { get; set; }
            }
        }


        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}