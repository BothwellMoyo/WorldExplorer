using WorldExplorer.Models;
using WorldExplorer.Services;

namespace WorldExplorer
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            //testing to see if it downloads the files
            StorageService storage = new StorageService();
            List<Country> countries = await storage.GetCountriesAsync();
            //loading to title temporarily
            Title = $"Loaded {countries.Count} countries";
        }

        private void OnCounterClicked(object? sender, EventArgs e)
        {
            count++;

            if (count == 1)
                CounterBtn.Text = $"Clicked {count} time";
            else
                CounterBtn.Text = $"Clicked {count} times";

            SemanticScreenReader.Announce(CounterBtn.Text);
        }
    }
}
