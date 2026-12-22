namespace WorldExplorer.Models;

// Information converted from JSON to C# using https://json2csharp.com/
public class CountryName
{
    public string? Common { get; set; }
    public string? Official { get; set; }
}

public class Currency
{
    public string? Code { get; set; }
    public string? Name { get; set; }
    public string? Symbol { get; set; }
}

public class Flags
{
    public string? Png { get; set; }
    public string? Svg { get; set; }
}

public class Country : ObservableObject
{
    // --- Raw JSON properties (populated by JsonSerializer) ---
    public string? Cca2 { get; set; }
    public string? Cca3 { get; set; }
    public CountryName? Name { get; set; }
    public List<string>? Capital { get; set; }
    public string? Region { get; set; }
    public string? Subregion { get; set; }
    public long? Population { get; set; }
    public double? Area { get; set; }
    public Flags? Flags { get; set; }
    public List<string>? Languages { get; set; }
    public List<Currency>? Currencies { get; set; }
    public List<string>? Borders { get; set; }
    public List<string>? Continents { get; set; }
    public List<double>? Latlng { get; set; }
    public bool? Landlocked { get; set; }
    public bool? Sovereign { get; set; }
    public bool? UnMember { get; set; }

    private bool _isFavourite;
    public bool IsFavourite
    {
        get => _isFavourite;
        set
        {
            _isFavourite = value;
            OnPropertyChanged();//calling property change for each country that is made favourite
            OnPropertyChanged(nameof(FavText));//changes with FavText
        }
    }
    public bool HasCapital
    {
        get
        {
            return Capital != null && Capital.Count > 0;
        }
    }

    public bool HasFlag => !string.IsNullOrWhiteSpace(FlagUrl);//true if a flag url exists
    public string FavText => IsFavourite ? "★" : "☆";//adding stars based on if favourite is true or false

    //safely displaying helpers, xaml is bound to this
    //takes the properties and formats it incase it has bad data
    public string DisplayName => Name?.Common ?? "Unknown";//making sure it falls back cleanly if name is null
    public string CapitalText => FirstCapital ?? "N/A"; //return n/a if no capital is available
    public string? FirstCapital => Capital is { Count: > 0 } ? Capital[0] : null; //if empty then return null
    public string RegionText => string.IsNullOrWhiteSpace(Region) ? "Unknown" : Region;//guards blank regions
    public string FlagUrl => Flags?.Png ?? "";//empty string avoids null image source problems
    public string PopulationText => Population?.ToString("N0") ?? "N/A";//formats population with thousands separators
    public string AreaText => Area is null ? "N/A" : $"{Area:#,##0.##} km²";//formats the area of falls back to N/A
    public string LanguagesText => Languages is { Count: > 0 } ? string.Join(", ", Languages) : "N/A";//joins languages with commas, or N/A if missing/empty
    public string CurrenciesText => Currencies is { Count: > 0 }
        ? string.Join(", ", Currencies.Select(c => $"{c.Name} ({c.Symbol})")) : "N/A";//formats each country with its symbol, or N/A if missing or empty
}