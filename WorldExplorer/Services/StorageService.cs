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
    }
}
