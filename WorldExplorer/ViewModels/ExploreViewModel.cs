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

        //calls the favourite inside Country.cs
        public Command<Country> ToggleFavourite{ get; }


        //to toggle run the ToggleFavourite Method
        public ExploreViewModel()
        {
            ToggleFavourite = new Command<Country>(ToggleFav);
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
