using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using WorldExplorer.Models;

namespace WorldExplorer.Services
{
    public class StorageService
    {
        //gives every viewModel and page one shared storage device object instead of creating a brand new one
        //every time we need files or counteies
        //so that every view model can access it and main page too
        //public static StorageService Instance { get; } = new();
        const string url = "https://raw.githubusercontent.com/DonH-ITS/jsonfiles/main/countries-2026.json";
       
        //keeping the application from hanging if internet is flaking
        static readonly HttpClient http = new() { Timeout = TimeSpan.FromSeconds(20)};

        //matching the jso property names to the c#, case insensitive
        static readonly JsonSerializerOptions serializer = new() { PropertyNameCaseInsensitive = true };

        //getting full path of a file in app data folder
        private string GetPath(string file)
        {
            return Path.Combine(FileSystem.Current.AppDataDirectory, file);
        }

        public async Task<List<Country>> GetCountriesAsync()
        {
            string path = GetPath("countries.json");
            if (File.Exists(path))
            {
                try
                {
                    //trying to read the file if it exists and return the list
                    //if it fails we delete it and move on
                    string savedJson = File.ReadAllText(path);
                    return Parse(savedJson);
                }
                catch
                {
                    File.Delete(path);
                }
            }
            try
            {
                //downloading the json file
                var json = await http.GetStringAsync(url);
                //parse it to check if its valid
                List<Country> list = Parse(json);
                //saving it to the paths file and returning a list
                await File.WriteAllTextAsync(path, json);
                //returning list after serialisation
                return list;
            }
            catch
            {
                //returning an empty list if parse fails
                return new List<Country>();
            }
        }
        //deserialises the json file into c# 
        private List<Country> Parse(string json)
        {
            //deserialising using the jsonoption object serialiser
            List<Country>? list = JsonSerializer.Deserialize<List<Country>>(json,serializer);
            //throw an exception if empty or null
            if (list is null || list.Count == 0)
                throw new JsonException("Empty");
            return list;
        }

        //saving and loading user settings, favourites and quiz history
        //turning an object into json text and writing it to a file
        //Load reads it back.
        public AppSettings LoadSettings()
        {
            try
            {
                string path = GetPath("settings.json");
                if (File.Exists(path))
                {
                    string json = File.ReadAllText(path);
                    AppSettings? settings = JsonSerializer.Deserialize<AppSettings>(json);
                    if (settings != null)
                    {
                        return settings;
                    }
                }
            }
            catch (Exception)
            {

            }
            return new AppSettings();
        }

        //saving settings into json format and reading it into a file
        public void SaveSettings(AppSettings settings)
        {
            try
            {
                string json = JsonSerializer.Serialize(settings);
                string path = GetPath("settings.json");
                File.WriteAllText(path, json);
            }
            catch(Exception) { }
        }

        //loading user data settings
        public UserData LoadUserData()
        {
            try
            {
                string path = GetPath("userdata.json");
                if (File.Exists(path))
                {
                    string json = File.ReadAllText(path);
                    UserData? data = JsonSerializer.Deserialize<UserData>(json);
                    if (data != null)
                    {
                        return data;
                    }
                }
            }
            catch (Exception)
            {

            }
            return new UserData();
        }

        //save user data
        public void SaveUserData(UserData data)
        {
            try
            {
                string json = JsonSerializer.Serialize(data);
                string path = GetPath("userdata.json");
                File.WriteAllText(path, json);
            }
            catch (Exception) { }
        }
    }
}
