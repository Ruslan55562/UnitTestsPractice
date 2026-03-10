using CountriesApi.Client;
using CountriesApi.Models;

namespace CountriesApi.Services;

public class CountryService
{
    private readonly IApiClient _apiClient;

    public CountryService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<Country?> GetCountryWithHighestPopulation()
    {
        var countries = await _apiClient.GetCountries();

        return countries
            .OrderByDescending(c => c.Population)
            .FirstOrDefault();
    }


    public async Task<Country?> GetCountryWithSmallestCapitalPopulation()
    {
        var countries = await _apiClient.GetCountries();
        var capitals = await _apiClient.GetCapitals();

        var result =
            from country in countries
            join capital in capitals
            on country.CapitalId equals capital.Id
            orderby capital.Population
            select country;

        return result.FirstOrDefault();
    }
}
