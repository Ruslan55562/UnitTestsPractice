namespace CountriesApi.Models;

public class Country
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public long Population { get; set; }

    public int CapitalId { get; set; }
}
