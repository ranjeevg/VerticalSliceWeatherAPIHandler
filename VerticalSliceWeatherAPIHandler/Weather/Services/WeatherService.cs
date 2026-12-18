using VerticalSliceWeatherAPIHandler.Weather.Data.Models;
using VerticalSliceWeatherAPIHandler.Weather.Data.DbContexts;

namespace VerticalSliceWeatherAPIHandler.Weather.Services;

public sealed class OpenMeteoService
    ([FromKeyedServices(WeatherSliceConstants.KeyedClientName)] HttpClient _client) 
    : IWeatherService
{
    public async Task<OpenMeteoAPIResponse> GetWeatherForecast(
        WeatherDataContext context,
        double latitude,
        double longitude,
        string timezone = "UTC-0700",
        string apiRequestParams = "temperature_2m,rain,snowfall")
    {
        // ask the HttpClientFactory for a configured and ready client
        
        // cancellation token
        CancellationToken token = CancellationToken.None;
        token.ThrowIfCancellationRequested();

        var queryParams = new Dictionary<string, string>
        {
            ["latitude"] = $"{latitude}",
            ["longitude"] = $"{longitude}",
            ["timezone"] = timezone,
            ["hourly"] = apiRequestParams
        };

        var UriParams = queryParams
            // select each entry in the hash table and formatting it as a string of format
            // [KeyName]=[Value]
            .Select(kv => $"{Uri.EscapeDataString(kv.Key)}={Uri.EscapeDataString(kv.Value?.ToString() ?? "<null>")}");

        string paramsStringForUri = String.Join("&", UriParams);

        string APIURI = $"{_client.BaseAddress?.ToString() ?? "NOT FOUND"}" +
                        "?" + paramsStringForUri;

        try
        {
            var response = await _client
                .GetFromJsonAsync<OpenMeteoAPIResponse>($"{APIURI}", token);

            // if null, return new object
            if (response is null)
                return new OpenMeteoAPIResponse();

            // call the service method to write to DB here
            
            // save data to PostgreSQL below (and extract to internal helper metheod when done) 
            // TODO: add in the call to write the weather data to PostgreSQL
            
            return response as OpenMeteoAPIResponse
                ?? throw new Exception("No data returned."); 
        }
        // for debugging purposes only.
        catch (Exception e)
        {
            throw new (e.Message); 
        }
    }

}
