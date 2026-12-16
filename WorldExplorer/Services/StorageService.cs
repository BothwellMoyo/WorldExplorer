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
        public static StorageService Instance { get; } = new();
        const string url = "https://raw.githubusercontent.com/DonH-ITS/jsonfiles/main/countries-2026.json";
       
        //keeping the application from hanging if internet is flaking
        static readonly HttpClient http = new() { Timeout = TimeSpan.FromSeconds(20)};

        //matching the jso property names to the c#, case insensitive
        static readonly JsonSerializerOptions serializer = new() { PropertyNameCaseInsensitive = true };

        //helper P(file) that gives the full path of a file inside the apps private data folder
        string P(string file) => Path.Combine(FileSystem.AppDataDirectory, file);

        public async Task<List<Country>> GetCountriesAsync()
        {
            var paths = P("countries.json");
            if (File.Exists(paths))
            {
                try
                {
                    //trying to read the file if it exists and return the list
                    //if it fails we delete it and move on
                    return Parse(await File.ReadAllTextAsync(paths));
                }
                catch
                {
                    File.Delete(paths);
                }
            }
            try
            {
                //downloading the json file
                var json = await http.GetStringAsync(url);
                //parse it to check if its valid
                var list = Parse(json);
                //saving it to the paths file and returning a list
                await File.WriteAllTextAsync(paths, json);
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
        static List<Country> Parse(string json)
        {
            //deserialising using the jsonoption object serialiser
            var list = JsonSerializer.Deserialize<List<Country>>(json,serializer);
            //throw an exception if empty or null
            if (list is null || list.Count == 0)
                throw new JsonException("Empty");
            return list;
        }

        //allows me to use any data tyoe for both save and load methods, generic type placeholder
        //T stands in for whatever type was passed when the method is called
        public T Load<T>(String file) where T: new()
        {
            var path = P(file);
            if (File.Exists(file))
            {
                return JsonSerializer.Deserialize<T>(File.ReadAllText(path)) ?? new T();
            }
            return new T();
        }

        //saving the data like appData, userData, settingsData or any data into a json format
        public void Save<T>(string file, T data)
        {
            try
            {
                File.WriteAllText(file, JsonSerializer.Serialize(data));
            }
            catch { }
        }
    }
}
