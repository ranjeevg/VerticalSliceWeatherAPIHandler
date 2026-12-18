namespace VerticalSliceWeatherAPIHandler.Weather;

public static class WeatherSliceConstants
{
    public const string
        WeatherDBSchema = "weather_forecasts",
        KeyedClientName = "weatherForecastService",
        URI = "https://api.open-meteo.com/v1/forecast",
        URLPrefix = "/api/weather",
        URITags = "GetWeatherForecast";

    public const int
        MaxBatchSize = 200;
}

public static class APIRoutes
{
    public const string
        WeatherForecaast = "/getWeatherForecast";
}