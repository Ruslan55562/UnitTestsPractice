using System.Text.Json;
using CountriesApi.Client;
using CountriesApi.Models;

namespace CountriesApi;

public class ApiClient : IApiClient
{
    private readonly HttpClient _httpClient;

    public ApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<Country>> GetCountries()
    {
        var response = await _httpClient.GetAsync("/country");

        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();

        return JsonSerializer.Deserialize<List<Country>>(json)!;
    }

    public async Task<List<Capital>> GetCapitals()
    {
        var response = await _httpClient.GetAsync("/capital");

        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();

        return JsonSerializer.Deserialize<List<Capital>>(json)!;
    }
}
