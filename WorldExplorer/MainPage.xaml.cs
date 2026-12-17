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

      

        private void RegionPicker_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Quiz_Clicked(object sender, EventArgs e)
        {

        }

        private void Compare_Clicked(object sender, EventArgs e)
        {

        }

        private void Settings_Clicked(object sender, EventArgs e)
        {

        }

        private void CountriesViewModel_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void Favourite_Clicked(object sender, EventArgs e)
        {

        }
    }
}
