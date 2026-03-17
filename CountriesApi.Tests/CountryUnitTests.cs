using CountriesApi.Client;
using CountriesApi.Models;
using CountriesApi.Services;
using Moq;

namespace CountriesApi.Tests;

public class CountryUnitTests
{
    private Mock<IApiClient> _apiMock;
    private CountryService _service;

    [SetUp]
    public void Setup()
    {
        _apiMock = new Mock<IApiClient>();
        _service = new CountryService(_apiMock.Object);
    }

    [Test]
    public async Task GetCountryWithHighestPopulation_WhenMultipleCountriesExist_ReturnsCountryWithMaxPopulation()
    {
        var countries = new List<Country>
    {
        new Country{Id=1, Name="Ukraine", Population=44130000, CapitalId=1},
        new Country{Id=2, Name="Germany", Population=83240000, CapitalId=2},
        new Country{Id=3, Name="France", Population=67390000, CapitalId=3},
        new Country{Id=4, Name="USA", Population=329500000, CapitalId=4},
        new Country{Id=5, Name="Great Britain", Population=67220000, CapitalId=5}
    };

        _apiMock.Setup(x => x.GetCountries()).ReturnsAsync(countries);

        var result = await _service.GetCountryWithHighestPopulation();

        Assert.That(result?.Name, Is.EqualTo("USA"),
            "The country with the highest population isn't the same as expected one");

    }


    [Test]
    public async Task GetCountryWithSmallestCapitalPopulation_WhenCountriesAndCapitalsExist_ReturnsCountryWithSmallestCapital()
    {
        var countries = new List<Country>
        {
            new Country{Id=1, Name="Ukraine", Population=44130000, CapitalId=1},
            new Country{Id=2, Name="Germany", Population=83240000, CapitalId=2},
            new Country{Id=3, Name="France", Population=67390000, CapitalId=3},
            new Country{Id=4, Name="USA", Population=329500000, CapitalId=4},
            new Country{Id=5, Name="Great Britain", Population=67220000, CapitalId=5}
        };

        var capitals = new List<Capital>
        {
            new Capital{Id=1, Name="Kyiv", Population=2884000},
            new Capital{Id=2, Name="Berlin", Population=3645000},
            new Capital{Id=3, Name="Paris", Population=2161000},
            new Capital{Id=4, Name="Washington", Population=7615000},
            new Capital{Id=5, Name="London", Population=8982000}
        };

        _apiMock.Setup(x => x.GetCountries()).ReturnsAsync(countries);
        _apiMock.Setup(x => x.GetCapitals()).ReturnsAsync(capitals);

        var result = await _service.GetCountryWithSmallestCapitalPopulation();

        Assert.That(result?.Name, Is.EqualTo("France"),
     "The country with the smallest capital population isn't the same as expected");

    }
}
