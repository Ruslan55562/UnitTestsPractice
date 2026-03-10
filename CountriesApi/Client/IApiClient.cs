using CountriesApi.Models;

namespace CountriesApi.Client;

public interface IApiClient
{
    Task<List<Country>> GetCountries();

    Task<List<Capital>> GetCapitals();
}
