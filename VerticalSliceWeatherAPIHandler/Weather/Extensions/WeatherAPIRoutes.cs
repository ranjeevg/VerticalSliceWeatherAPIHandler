using Microsoft.AspNetCore.Mvc;
using VerticalSliceWeatherAPIHandler.Weather.Data.DbContexts;
using VerticalSliceWeatherAPIHandler.Weather.Data.Models;

namespace VerticalSliceWeatherAPIHandler.Weather.Extensions;

/// <summary>
/// A handler for mapping endpoints related to the weather API.
/// </summary>
public static class WeatherEndpoints
{
    /// <summary>
    /// Handles mapping the APIs in this slice of the app, also keeping Program.cs clean.
    /// </summary>
    /// <param name="app"></param>
    /// <returns></returns>
    public static RouteGroupBuilder MapWeatherEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup(WeatherSliceConstants.URLPrefix)
            .WithTags(WeatherSliceConstants.URITags);
        
        // add routes to group following the pattern below
        // ' group.MapGet("<route path as string>", <async Task delegate>); '
        group.MapGet(APIRoutes.WeatherForecaast, GetWeatherForecast)
            .WithName(APIRoutes.WeatherForecaast);
        
        // eVenTuaLLy...
        return group;
    }

    /// <summary>
    /// Getting the forecast for a specified lat-long pair,
    /// <br />
    /// and optionally a timezone string.
    /// </summary>
    /// <returns></returns>
    private static async Task<IResult> GetWeatherForecast(
        [FromServices] WeatherDataContext context, [FromServices] IWeatherService weatherService, [FromKeyedServices(WeatherSliceConstants.KeyedClientName)] HttpClient _client)
    {
        // passing the factory and the coordinates to the DI-ed WeatherService for a response
        var response = await weatherService.GetWeatherForecast
            (context, .1030268, -122.8486433);

        return (response as OpenMeteoAPIResponse) is null
            ? Results.NotFound(response)
            : Results.Ok(response);
    }
}