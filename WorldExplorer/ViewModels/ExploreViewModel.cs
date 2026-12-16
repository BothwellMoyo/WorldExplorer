using System.Collections.ObjectModel;
using WorldExplorer.Models;
using WorldExplorer.Services;

namespace WorldExplorer.ViewModels
{

    public class ExploreViewModel : ObservableObject
    {
        //uses the shared instance so that this file can load countries, settings and favourites
        readonly StorageService _storage = StorageService.Instance;

        //backing fields
        string _search="",_region="All",_sort="Name",_status="";

        //loading the settings to the page view model
        public async Task LoadSettingsAsync()
        {
            //loading app settings from json
            var settings = _storage.Load<AppSettings>("settings.json");
            //loading user data from json
            var userData = _storage.Load<UserData>("userdata.json");
            //loading the countries
            var _countries = await _storage.GetCountriesAsync();

            foreach(var country in _countries)
            {
                //for every country which is favourite that contains a displayName
                country.IsFavourite = userData.Favourites.Contains(country.DisplayName);
                //rebuilding regions and putting it in a distinct order then raising onpropertychanged for regions
                Regions = new List<string> { "All" };
                Regions.AddRange(_countries.Select(country => country.Region).Distinct().OrderBy(r => r));
                OnPropertyChanged(nameof(Regions));
                //using the saved default region and default sorting if they exist in the lists otherwise use All/ order by name
                //then raising onpropertychanged
                _region = Regions.Contains(settings.DefaultRegion) ? settings.DefaultRegion : "All";
                _sort = SortOptions.Contains(settings.DefaultSort) ? settings.DefaultSort : "Name";
                OnPropertyChanged(nameof(SelectedRegion));
                OnPropertyChanged(nameof(SelectedSort));
                Apply();
            }
            
        }

        //to toggle run the ToggleFavourite Method
        public Command<Country> ToggleFavouriteCommand { get; }
        public ExploreViewModel()
        {
            ToggleFavouriteCommand = new Command<Country>(ToggleFav);
        }
        
        public string Status
        {
            get => _status;
            set
            {
                if (value is null) return;
                _status = value;
                OnPropertyChanged();
            }
        }
        public string SelectedSort
        {
            get => _sort;
            set
            {
                if (value is null) return;
                _sort = value;
                OnPropertyChanged();
                Apply();
            }
        }

        public string SelectedRegion
        {
            get => _region;
            set
            {
                if (value is null) return;
                _region = value;
                OnPropertyChanged();
                Apply();
            }
        }
        public string Search
        {
            get => _search;
            set
            {
                _search = value;
                OnPropertyChanged();
                //refreshing the list
                Apply();
            }
        }

        //shown to the screen, only getter
        public ObservableCollection<Country> Countries { get; } = new();

        public List<string> Regions { get; set; } = new()
        {
            //default regions
            "All"
        };

        public List<string> SortOptions { get; } = new()
        {
            //Sorting options
            "Name","Population","Area"
        };

        public void Apply()
        {

        }
    }
}
