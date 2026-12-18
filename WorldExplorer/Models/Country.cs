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
    public string FavText => IsFavourite ? "★" : "☆";//adding stars based on if favourite is true or false

    //safely displaying helpers, xaml is bound to this
    public string DisplayName => Name?.Common ?? "Unknown";//making sure it falls back cleanly if name is null
    public string CapitalText => FirstCapital ?? "N/A"; //return n/a if null
    public string? FirstCapital => Capital is { Count: > 0 } ? Capital[0] : null; //if empty then return null
    public string RegionText => string.IsNullOrWhiteSpace(Region) ? "Unknown" : Region;//if not valid return unknown
    public string FlagUrl => Flags?.Png ?? "";
    public string PopulationText => Population?.ToString("N0") ?? "N/A";//return n/a if population is null
    public string AreaText => Area is null ? "N/A" : $"{Area:#,##0.##} km²";//return n/a if area is null
    public string LanguagesText => Languages is { Count: > 0 } ? string.Join(",", Languages) : "N/A";
    public string CurrenciesText => Currencies is { Count: > 0 }
        ? string.Join(",", Currencies.Select(c => $"{c.Name} ({c.Symbol})")) : "N/A";
}