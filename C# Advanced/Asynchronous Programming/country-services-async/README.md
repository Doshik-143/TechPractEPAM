# Country Service. Async I/O bound operations

An advanced level task for practicing asynchronous programming for I/O bound operations with the [REST Countries API v5](https://restcountries.com/docs).

You will work with `Task` / `Task<TResult>`, `async`/`await`, synchronous and asynchronous HTTP clients, and JSON deserialization.

Estimated time: **4h**.

## What you implement

Your work is in the **`CountryServices`** project — implement the four methods in **`CountryService.cs`**.

| Already provided (do not rewrite) | You implement |
|---|---|
| `ICountryService`, `Country`, `LocalCurrency` | HTTP requests and JSON mapping in `CountryService.cs` |
| `RestCountriesApiModels.cs` (v5 JSON types) | Sync methods with **`WebClient`** |
| Constants and `currencyCountries` cache field in `CountryService` | Async methods with **`HttpClient`** and **`async`/`await`** |
| Tests in `CountryServices.Tests` | Deserialize with **`JsonSerializer`**, validate input, map to `LocalCurrency` / `Country` |

Tests in this repository are for **local verification only**. On [Autocode](https://autocode.epam.com/) your library is checked with a **separate instructor test suite** and an in-process mock API. You do not submit or modify those tests.

## REST Countries API v5

Default base URL: `https://api.restcountries.com/countries/v5` (override with `RESTCOUNTRIES_API_BASE_URL` when set).

- Currency by ISO code: `GET {baseUrl}/codes.alpha_2/{code}` or `{baseUrl}/codes.alpha_3/{code}`
- Country by capital: `GET {baseUrl}/capitals/{capital}`
- Header on every request: `Authorization: Bearer {api_key}` (`RESTCOUNTRIES_API_KEY`)

Deserialize responses with the types in **`RestCountriesApiModels.cs`**. Public docs and older examples may show legacy paths such as `/alpha/` — use the endpoints above for this assignment.

## Prerequisites (local tests only)

A personal API key is required to run `dotnet test` on your machine. **Autocode does not require a key.**

1. Register at [restcountries.com/sign-up](https://restcountries.com/sign-up) (free tier: 500 requests/month).
2. Store the key using **one** of the options below.

Your `CountryService` reads:
- `RESTCOUNTRIES_API_KEY` — required for real API calls;
- `RESTCOUNTRIES_API_BASE_URL` — optional; grading on Autocode sets this to a mock server.

Do **not** hardcode the key in `CountryService.cs`. The constant names in `CountryService` are environment variable **names**, not the key value.

### Configure the API key

| Way | When to use |
|-----|-------------|
| **User Secrets** (recommended) | per-project, not committed to git |
| **Windows environment variable** | system-wide or per-user |
| **PowerShell (current session)** | quick one-time run |

**User Secrets:**

```powershell
dotnet user-secrets set RESTCOUNTRIES_API_KEY "your_api_key_here" --project CountryServices.Tests
dotnet test
```

The test project copies the value from User Secrets into `RESTCOUNTRIES_API_KEY` if it is not already set.

**Windows environment variable:** name `RESTCOUNTRIES_API_KEY`, value = your key. Restart the terminal/IDE after changing it.

**PowerShell (session only):**

```powershell
$env:RESTCOUNTRIES_API_KEY = "your_api_key_here"
dotnet test
```

## Local vs Autocode

| | **Your machine** | **Autocode** |
|---|---|---|
| What is tested | `CountryServices` + tests from this repo | Your `CountryServices` + instructor tests |
| API | Real REST Countries v5 | In-process mock |
| API key | **Required** | **Not required** |
| Command | `dotnet test` | configured by the platform |

Without a key, local tests fail with instructions how to register and save the key.

## Recommended workflow

1. Register and save your API key (local development).
2. Implement `CountryService` (sync: `WebClient`, async: `HttpClient`, both: `JsonSerializer`).
3. Run `dotnet test` locally.
4. Push and submit on Autocode — no extra setup.

## Learning materials

- [Async/await in C#](https://docs.microsoft.com/en-us/dotnet/csharp/programming-guide/concepts/async/)
- [WebClient](https://docs.microsoft.com/en-us/dotnet/api/system.net.webclient) — synchronous methods
- [HttpClient](https://docs.microsoft.com/en-us/dotnet/api/system.net.http.httpclient) — asynchronous methods
- [JsonSerializer](https://docs.microsoft.com/en-us/dotnet/api/system.text.json.jsonserializer)
- [REST Countries API docs](https://restcountries.com/docs) — use the **v5** endpoints listed above

Compare sync and async implementations and note when you would prefer each approach.

## Running tests

From the repository root:

```powershell
dotnet test
```

Or run tests in `CountryServices.Tests` from Visual Studio / Rider.

Tests call the real API sequentially to stay within the free-tier request limit.
