using WorldExplorer.Models;
using WorldExplorer.Services;
using WorldExplorer.ViewModels;
using WorldExplorer.Views;

namespace WorldExplorer
{
    public partial class MainPage : ContentPage
    {
        private bool _isLoaded = false;

        //connecting the xaml to the exploreviewmodel.cs
        private ExploreViewModel _viewModel;
        //raised when a user taps a country so side bar can open the details page
        public event Action<Country>? CountrySelected;

        public MainPage()
        {
            InitializeComponent();
            _viewModel = new ExploreViewModel();
            BindingContext = _viewModel;
            AppSettings settings = new StorageService().LoadSettings();
            SettingsViewModel.ApplyTheme(settings.Theme);
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            if (_isLoaded)
            {
                //if the page is already loaded do nothing
                return;
            }
            _isLoaded = true;
            //loading saved settings
            await _viewModel.LoadAsync();
            //finds index of selected region inside the picker
            //selects that item so the picker matches loaded settings and triggers function in it
            RegionPicker.SelectedIndex = RegionPicker.Items.IndexOf(_viewModel.SelectedRegion);

        }

      

        private void RegionPicker_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (RegionPicker.SelectedIndex < 0)
            {
                return;
            }
            //triggering the viewModel
            _viewModel.SelectedRegion = RegionPicker.Items[RegionPicker.SelectedIndex];
        }

        private async void Quiz_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new QuizPage());
        }

        private async void Compare_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ComparePage());
        }

        private async void Settings_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new SettingsPage());
        }

        private async void CountriesViewModel_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.Count == 0)
            {
                return;
            }
            //grab the selected country, clear the highlight so it can be tapped again
            //and notifiying sidebarpage
            Country country = (Country)e.CurrentSelection[0];
            CountriesViewModel.SelectedItem = null;
            CountrySelected?.Invoke(country);
        }

        private void Favourite_Clicked(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            Country country = (Country)button.BindingContext;
            _viewModel.ToggleFavourite(country);
        }

        public async Task EnsureLoadedAsync()
        {
            //loads the countries and settings so if region picker isnt updated
            //afterward it can stay out of sync on first load
            await _viewModel.LoadAsync();
            RegionPicker.SelectedIndex = RegionPicker.Items.IndexOf(_viewModel.SelectedRegion);
        }

    }
}
