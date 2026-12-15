using System;
using System.Collections.Generic;
using System.Text;

namespace WorldExplorer.Models
{
    //class holding the users data
    public class AppSettings : ObservableObject
    {
        private string _theme = "";
       //holds the theme and calls propertyChanged if its changed in the settings page
        public string Theme
        {
            get => _theme;
            set
            {
                if (_theme == value) return;
                _theme = value;
                OnPropertyChanged();
            }
        }
    }
}
