using System;
using System.Collections.Generic;
using System.Text;

namespace WorldExplorer.Models
{
    //class holding the users data
    public class AppSettings
    {
        public string Theme { get; set; } = "System";//holds the theme name
        public string DefaultRegion { get; set; } = "All";//holds the default region
        public string DefaultSort { get; set; } = "Name";//holds type of sort,name,population etc
        public int QuizLength { get; set; } = 5;//holds quiz length
        public string? CustomImagePath { get; set; }//holds image path, can be null
    
    }
}
