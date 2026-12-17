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

        private StorageService _storage = new StorageService();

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
                ApplyFilters();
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
                ApplyFilters();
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
            ApplyFilters();
        }

        //searching, filtering, and sorting
        //rebuilding what the user sees whenever search, region or sort changes
        //looping through the whole list keeping countries that match, sorting them with a switch
        //full list is never changed and clearing it brings back every country
        private void ApplyFilters()
        {
            List<Country> matches = new List<Country>();
            foreach (Country country in _allCountries)
            {
                //adding a country if it matches the search text and the region or its All
                bool matchesSearch = _searchText == "" || country.DisplayName.ToLower().Contains(_searchText.ToLower());
                bool matchesRegion = _selectedRegion == "All" || country.RegionText.Contains(_selectedRegion);
                //if both are true then it adds the country to the list matches
                if (matchesSearch && matchesRegion)
                {
                    matches.Add(country);
                }
            }
            //sorting matches in the Observable collection based on the sort
            switch (_sortBy)
            {
                case "Population":
                    Countries = new ObservableCollection<Country>(matches.OrderByDescending(c => c.Population));
                    break;
                case "Area":
                    Countries = new ObservableCollection<Country>(matches.OrderByDescending(c => c.Area));
                    break;
                default:
                    Countries = new ObservableCollection<Country>(matches.OrderByDescending(c => c.DisplayName));
                    break;
            }

            //showing results based on matches
            if (_allCountries.Count == 0)
            {
                StatusText = "No countries in list. Connect to the internet";
            }
            else
            {
                StatusText = Countries.Count + " Countries";
            }
        }
        //sorting countries when a sort button is pressed. stores the choice and refreshes
        private void SortCountries(string sortBy)
        {
            //storing the sort which is a button pressed either by population, area, or All then refreshes
            _sortBy = sortBy;
            ApplyFilters();
        }

        //ToggleFavourite runs when a star is pressed, saves the favourite names so they are still there after the app restarts
        private void ToggleFavourite(Country country)
        {
            //flipping the favourite
            country.IsFavourite = !country.IsFavourite;
            //loading fresh userdata, if favourite is now true add the country's displayname to favourites
            //otherise removes it
            UserData userdata = new UserData();
            if (country.IsFavourite)
            {
                userdata.Favourites.Add(country.DisplayName);
            }
            else userdata.Favourites.Remove(country.DisplayName);
            //saving it to the json file so it can be read later
            _storage.SaveUserData(userdata);
        }
    }
}
