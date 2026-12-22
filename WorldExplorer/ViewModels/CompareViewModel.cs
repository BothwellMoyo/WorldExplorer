using System;
using System.Collections.Generic;
using System.Text;
using WorldExplorer.Models;
using WorldExplorer.Services;

namespace WorldExplorer.ViewModels
{
    public class CompareViewModel:ObservableObject
    {
        //keeps the list of countries and their names,
        //when picker index changes, the page tells the view model which country was chosen
        //and the summary sentence is recalculated

        private Country? _countryA;
        private Country? _countryB;
        private List<string> _countryNames = new();
        private List<Country> _countries = new List<Country>();
        private string _summary = "Pick two countries";

        public List<string> CountryNames { 
            get => _countryNames;
            set
            {
                _countryNames = value;
                OnPropertyChanged();
            } 
        }
        public Country? CountryA
        {
            get => _countryA;
            set
            {
                _countryA = value;
                OnPropertyChanged();
            }
        }
        public Country? CountryB
        {
            get => _countryB;
            set
            {
                _countryB = value;
                OnPropertyChanged();
            }
        }
        public string Summary
        {
            get => _summary;
            set
            {
                _summary = value;
                OnPropertyChanged();
            }
        }
        
        //use GetCountriesAsync method gets countries from storageservice into _countries,
        //loop to fill a new list of names
        //set country names
        public async Task LoadAsync()
        {
            //use GetCountriesAsync method gets countries from storageservice into _countries,
            StorageService storage = new StorageService();
            _countries = await storage.GetCountriesAsync();
            List<string> names = new List<string>();
            //loop to fill a new list of names
            foreach (Country country in _countries)
            {
                //set country names
                //avoids updating country names every time a name is added becaused of OnProperty Changed
                names.Add(country.DisplayName);
            }
            CountryNames = names;
        }

        //choosing the country and getting the summary
        public void ChooseA(int index)
        {
            if (index < 0) return;
            CountryA = _countries[index];
            UpdateSummary();
        }

        //choosing the country and getting the summary
        public void ChooseB(int index)
        {
            if (index < 0) return;
            CountryB = _countries[index];
            UpdateSummary();
        }

        //Updates the page when two countries are chosen
        public void UpdateSummary()
        {
            if (_countryA == null|| _countryB == null)
            {
                Summary = "Pick two countries";
            }
            else
            {
                //displaying the one with the larger population
                if (_countryA.Population > _countryB.Population)
                {
                    Summary = "Country " + _countryA.DisplayName + " has a larger population than Country " + _countryB.DisplayName;
                }
                else if (_countryB.Population > _countryA.Population)
                {
                    Summary = "Country " + _countryB.DisplayName + " has a larger population than Country " + _countryA.DisplayName;
                }
                else Summary = "Both countries have the same population";
            }
        }
    }
}
