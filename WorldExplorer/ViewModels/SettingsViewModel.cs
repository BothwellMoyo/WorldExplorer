using System;
using System.Collections.Generic;
using System.Text;
using WorldExplorer.Models;
using WorldExplorer.Services;

namespace WorldExplorer.ViewModels
{
    public class SettingsViewModel:ObservableObject
    {
        //storing values in app settings model
        private StorageService _storage = new StorageService();
        private AppSettings _settings;

        public Command PickImageCommand { get; }
        public SettingsViewModel()
        {
            //loading settings when called
            _settings = _storage.LoadSettings();
            PickImageCommand = new Command( async () => await PickImage());
        }

        //getting settings from Storage service and saving them to storage service
        public string Theme
        {
            get => _settings.Theme;
            set
            {
                _settings.Theme = value;
                OnPropertyChanged();
                _storage.SaveSettings(_settings);
                ApplyTheme(value);
            }
        }
        public string DefaultRegion
        {
            get => _settings.DefaultRegion;
            set
            {
                _settings.DefaultRegion = value;
                OnPropertyChanged();
                _storage.SaveSettings(_settings);
            }
        }
        public string DefaultSort
        {
            get => _settings.DefaultSort;
            set
            {
                _settings.DefaultSort = value;
                OnPropertyChanged();
                _storage.SaveSettings(_settings);
            }
        }

        public int QuizLength
        {
            get => _settings.QuizLength;
            set
            {
                _settings.QuizLength = value;
                OnPropertyChanged();
                _storage.SaveSettings(_settings);
            }
        }

        // applies the theme and lets the user pick and image that is still there after a restart
        // picker gives a temporary file, so copy into app data folder 
        //save only its file name.
        public static void ApplyTheme(string theme)
        {
            if (Application.Current is null) return;
            switch (theme)
            {
                case "Light":
                    Application.Current.UserAppTheme = AppTheme.Light;
                    break;
                case "Dark":
                    Application.Current.UserAppTheme = AppTheme.Dark;
                    break;
                default:
                    Application.Current.UserAppTheme = AppTheme.Unspecified;
                    break;
            }
        }
        //custom image rebuilds full path of image when it loads
        public ImageSource? CustomImage
        {
            get
            {
                //check if string is empty or null
                if (string.IsNullOrEmpty(_settings.CustomImagePath))
                {
                    return null;
                }
                //gets the path from the custom image path from the storage settings
                string path = Path.Combine(FileSystem.AppDataDirectory, _settings.CustomImagePath);
                if (File.Exists(path))
                {
                    return ImageSource.FromFile(path);
                }
                return null;
            }
        }
        //lets the user pick a photo from the device
        //copy it into the apps own private folder
        //remember its filename,
        //tell the screen to show the image
        public async Task PickImage()
        {
            try
            {
                //opens the phone/computer's picker and waits for the user to choose an image
                FileResult? result = await FilePicker.Default.PickAsync(new PickOptions { FileTypes = FilePickerFileType.Images });
                //if the user picks nothing then do nothing
                if (result == null)
                {
                    return;
                }
                //makes new filename using the date timestamp and path extension like jpg
                //gurantees it wont overwrite a previously picked image and avoid wierd spaces or symbols in filenames
                string newName = "custom_" + DateTime.Now.Ticks + Path.GetExtension(result.FileName);
                //opens the image the user picked
                using Stream input = await result.OpenReadAsync();
                //creates a new empty file inside the apps appdirectory using newName as the name of the file
                using FileStream output = File.Create(Path.Combine(FileSystem.Current.AppDataDirectory, newName));
                //copies the image data into the new file
                await input.CopyToAsync(output);
                //writes the new file name into our settings object and saves it to the pc or phone
                _settings.CustomImagePath = newName;
                _storage.SaveSettings(_settings);
                //updates the page with a new image
                OnPropertyChanged(nameof(CustomImage));
            }
            catch(Exception e)
            {
                //if anything goes wrong display an alert
                await Shell.Current.DisplayAlertAsync("Error: ",e.Message, "Ok");
            }
        }
    }
}
