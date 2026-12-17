using System.Collections.ObjectModel;
using WorldExplorer.Models;
using WorldExplorer.Services;

namespace WorldExplorer.ViewModels
{

    public class ExploreViewModel : ObservableObject
    {
        //pages bind to these properties
        private string _statusText = "";
        private string _searchText = "";
        private string _selectedRegion = "";
        private string _sortBy = "Name";
        private List<Country> _allCountries = new List<Country>();


        //sort command of string running in constructor running SortCountries
        Command<string> SortCommand { get; }

        public ExploreViewModel()
        {
            SortCommand = new Command<string>(SortCountries);
        }
        
        public string SortBy
        {
            get => _sortBy;
            set
            {
                _sortBy = value;
                OnPropertyChanged();
            }
        }
        public string StatusText
        {
            get => _statusText;
            set
            {
                _statusText = value;
                OnPropertyChanged();
            }
        }
        
        //selected region
        public string SelectedRegion
        {
            get => _selectedRegion;
            set
            {
                _selectedRegion = value ?? "";
                OnPropertyChanged();
            }
        }
        //Searching text
        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value ?? "";//backup value if value is null
                OnPropertyChanged();
            }
        }

        private ObservableCollection<Country> _countries = new();
        public ObservableCollection<Country> Countries
        {
            get => _countries;
            set
            {
                _countries = value;
                OnPropertyChanged();
            }
        }

        //loading saved settings
        public async Task LoadAsync()
        {
            StorageService _storage = new StorageService();
            AppSettings settings = _storage.LoadSettings();//returns Appsettings with defaults if file is not found
            _selectedRegion = settings.DefaultRegion;//sets the region filter
            _sortBy = settings.DefaultSort;//sets the sorting mode

            //loading all the countries into the list
            _allCountries = await _storage.GetCountriesAsync();

            //load the user data and looping through all countries, setting isFavourite to true when the favaourite list contains 
            //its display name
            UserData userdata = new UserData();
            foreach (Country country in _allCountries)
            {
                country.IsFavourite = userdata.Favourites.Contains(country.DisplayName);
            }
            //ApplyFilters();
        }

        //searching, filtering, and sorting
        //rebuilding what the user sees whenever search, region or sort changes
        //looping through the whole list keeping countries that match, sorting them with a switch
        //full list is never changed and clearing it brings back every country

    }
}
