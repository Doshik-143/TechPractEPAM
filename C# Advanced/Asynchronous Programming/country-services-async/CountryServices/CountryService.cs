using System.Net;
using System.Text.Json;

namespace CountryServices;

/// <summary>
/// Provides information about country local currency from RESTful API
/// <see><cref>https://restcountries.com/docs</cref></see>.
/// </summary>
public class CountryService : ICountryService
{
    private const string DefaultServiceUrl = "https://api.restcountries.com/countries/v5";
    private const string ServiceUrlEnvironmentVariable = "RESTCOUNTRIES_API_BASE_URL";
    private const string ApiKeyEnvironmentVariable = "RESTCOUNTRIES_API_KEY";

    private readonly Dictionary<string, WeakReference<LocalCurrency>> currencyCountries = [];

    /// <summary>
    /// Gets information about currency by country code synchronously.
    /// </summary>
    /// <param name="alpha2Or3Code">ISO 3166-1 2-letter or 3-letter country code.</param>
    /// <see><cref>https://en.wikipedia.org/wiki/List_of_ISO_3166_country_codes</cref></see>
    /// <returns>Information about country currency as <see cref="LocalCurrency"/>>.</returns>
    /// <exception cref="ArgumentException">Throw if countryCode is null, empty, whitespace or invalid country code.</exception>
    public LocalCurrency GetLocalCurrencyByAlpha2Or3Code(string? alpha2Or3Code)
    {
        if (string.IsNullOrWhiteSpace(alpha2Or3Code))
        {
            throw new ArgumentException(null, nameof(alpha2Or3Code));
        }

        if (this.currencyCountries.TryGetValue(alpha2Or3Code, out WeakReference<LocalCurrency>? weakReference) && weakReference.TryGetTarget(out LocalCurrency? cached))
        {
            return cached;
        }

        string baseUrl = GetBaseUrl();
        string apiKey = GetApiKey();

        using WebClient client = CreateWebClient(apiKey);

        string endpoint = GetCodeEndpoint(alpha2Or3Code);
        Uri requestUri = new ($"{baseUrl}/{endpoint}/{alpha2Or3Code}");

        try
        {
            CountryRecord country = GetCountryRecord(client, requestUri);
            LocalCurrency currency = CreateLocalCurrency(country);
            this.currencyCountries[alpha2Or3Code] = new WeakReference<LocalCurrency>(currency);
            return currency;
        }
        catch (WebException)
        {
            throw new ArgumentException(null, nameof(alpha2Or3Code));
        }
        catch (InvalidOperationException)
        {
            throw new ArgumentException(null, nameof(alpha2Or3Code));
        }
    }

    /// <summary>
    /// Gets information about currency by country code asynchronously.
    /// </summary>
    /// <param name="alpha2Or3Code">ISO 3166-1 2-letter or 3-letter country code.</param>
    /// <see><cref>https://en.wikipedia.org/wiki/List_of_ISO_3166_country_codes</cref></see>.
    /// <param name="token">Token for cancellation asynchronous operation.</param>
    /// <returns>Information about country currency as <see cref="LocalCurrency"/>>.</returns>
    /// <exception cref="ArgumentException">Throw if countryCode is null, empty, whitespace or invalid country code.</exception>
    public Task<LocalCurrency> GetLocalCurrencyByAlpha2Or3CodeAsync(string? alpha2Or3Code, CancellationToken token)
    {
        if (string.IsNullOrWhiteSpace(alpha2Or3Code))
        {
            throw new ArgumentException(null, nameof(alpha2Or3Code));
        }

        return this.GetLocalCurrencyByAlpha2Or3CodeCoreAsync(alpha2Or3Code, token);
    }

    /// <summary>
    /// Gets information about the country by the country capital synchronously.
    /// </summary>
    /// <param name="capital">Capital name.</param>
    /// <returns>Information about the country as <see cref="Country"/>>.</returns>
    /// <exception cref="ArgumentException">Throw if the capital name is null, empty, whitespace or nonexistent.</exception>
    public Country GetCountryInfoByCapital(string? capital)
    {
        if (string.IsNullOrWhiteSpace(capital))
        {
            throw new ArgumentException(null, nameof(capital));
        }

        string baseUrl = GetBaseUrl();
        string apiKey = GetApiKey();

        using WebClient client = CreateWebClient(apiKey);

        Uri requestUri = new ($"{baseUrl}/capitals/{Uri.EscapeDataString(capital)}");

        try
        {
            CountryRecord country = GetCountryRecord(client, requestUri);
            return CreateCountry(country);
        }
        catch (WebException)
        {
            throw new ArgumentException(null, nameof(capital));
        }
        catch (InvalidOperationException)
        {
            throw new ArgumentException(null, nameof(capital));
        }
    }

    /// <summary>
    /// Gets information about the currency by the country capital asynchronously.
    /// </summary>
    /// <param name="capital">Capital name.</param>
    /// <param name="token">Token for cancellation asynchronous operation.</param>
    /// <returns>Information about the country as <see cref="Country"/>>.</returns>
    /// <exception cref="ArgumentException">Throw if the capital name is null, empty, whitespace or nonexistent.</exception>
    public Task<Country> GetCountryInfoByCapitalAsync(string? capital, CancellationToken token)
    {
        if (string.IsNullOrWhiteSpace(capital))
        {
            throw new ArgumentException(null, nameof(capital));
        }

        return GetCountryInfoByCapitalCoreAsync(capital, token);
    }

    private static string GetBaseUrl()
    {
        return Environment.GetEnvironmentVariable(ServiceUrlEnvironmentVariable) ?? DefaultServiceUrl;
    }

    private static string GetApiKey()
    {
        return Environment.GetEnvironmentVariable(ApiKeyEnvironmentVariable) ?? throw new InvalidOperationException("RESTCOUNTRIES_API_KEY is not configured.");
    }

    private static WebClient CreateWebClient(string apiKey)
    {
        WebClient client = new ();
        client.Headers.Add(HttpRequestHeader.Authorization, $"Bearer {apiKey}");
        return client;
    }

    private static HttpClient CreateHttpClient(string apiKey)
    {
        HttpClient client = new ();
        client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", apiKey);
        return client;
    }

    private static LocalCurrency CreateLocalCurrency(CountryRecord country)
    {
        CurrencyRecord? currency = country.Currencies?.FirstOrDefault();

        if (currency is null)
        {
            throw new InvalidOperationException("Currency information is missing.");
        }

        return new LocalCurrency
        {
            CountryName = country.Names?.Common,
            CurrencyCode = currency.Code,
            CurrencySymbol = currency.Symbol,
        };
    }

    private static Country CreateCountry(CountryRecord country)
    {
        return new Country
        {
            Name = country.Names?.Common,
            CapitalName = country.Capitals?.FirstOrDefault()?.Name,
            Area = country.Area?.Kilometers ?? 0,
            Population = country.Population,
            Flag = country.Flag?.UrlPng ?? country.Flag?.UrlSvg,
        };
    }

    private static CountryRecord GetCountryRecord(WebClient client, Uri requestUri)
    {
        string json = client.DownloadString(requestUri);
        RestCountriesResponse? response = JsonSerializer.Deserialize<RestCountriesResponse>(json);
        return response?.Data?.Objects?.FirstOrDefault() ?? throw new InvalidOperationException("Country information is missing.");
    }

    private static async Task<CountryRecord> GetCountryRecordAsync(HttpClient client, Uri requestUri, CancellationToken token)
    {
        using HttpResponseMessage response = await client.GetAsync(requestUri, HttpCompletionOption.ResponseHeadersRead, token);

        response.EnsureSuccessStatusCode();

        string json = await response.Content.ReadAsStringAsync(token);
        RestCountriesResponse? result = JsonSerializer.Deserialize<RestCountriesResponse>(json);

        return result?.Data?.Objects?.FirstOrDefault() ?? throw new InvalidOperationException("Country information is missing.");
    }

    private static string GetCodeEndpoint(string alpha2Or3Code)
    {
        return alpha2Or3Code.Length switch
        {
            2 => "codes.alpha_2",
            3 => "codes.alpha_3",
            _ => throw new ArgumentException(null, nameof(alpha2Or3Code)),
        };
    }

    private static async Task<Country> GetCountryInfoByCapitalCoreAsync(string capital, CancellationToken token)
    {
        string baseUrl = GetBaseUrl();
        string apiKey = GetApiKey();

        using HttpClient client = CreateHttpClient(apiKey);

        Uri requestUri = new ($"{baseUrl}/capitals/{Uri.EscapeDataString(capital)}");

        try
        {
            CountryRecord country = await GetCountryRecordAsync(client, requestUri, token);
            return CreateCountry(country);
        }
        catch (HttpRequestException)
        {
            throw new ArgumentException(null, nameof(capital));
        }
        catch (InvalidOperationException)
        {
            throw new ArgumentException(null, nameof(capital));
        }
    }

    private async Task<LocalCurrency> GetLocalCurrencyByAlpha2Or3CodeCoreAsync(string alpha2Or3Code, CancellationToken token)
    {
        if (this.currencyCountries.TryGetValue(
            alpha2Or3Code,
            out WeakReference<LocalCurrency>? weakReference)
        && weakReference.TryGetTarget(out LocalCurrency? cached))
        {
            return cached;
        }

        string baseUrl = GetBaseUrl();
        string apiKey = GetApiKey();

        using HttpClient client = CreateHttpClient(apiKey);

        string endpoint = GetCodeEndpoint(alpha2Or3Code);
        Uri requestUri = new ($"{baseUrl}/{endpoint}/{alpha2Or3Code}");

        try
        {
            CountryRecord country = await GetCountryRecordAsync(client, requestUri, token);
            LocalCurrency currency = CreateLocalCurrency(country);

            this.currencyCountries[alpha2Or3Code] =
                new WeakReference<LocalCurrency>(currency);
            return currency;
        }
        catch (HttpRequestException)
        {
            throw new ArgumentException(null, nameof(alpha2Or3Code));
        }
        catch (InvalidOperationException)
        {
            throw new ArgumentException(null, nameof(alpha2Or3Code));
        }
    }
}
