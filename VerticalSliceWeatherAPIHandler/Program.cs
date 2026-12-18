using Microsoft.EntityFrameworkCore;
using VerticalSliceWeatherAPIHandler.Weather;
using VerticalSliceWeatherAPIHandler.Weather.Data.DbContexts;
using VerticalSliceWeatherAPIHandler.Weather.Data.Models;
using VerticalSliceWeatherAPIHandler.Weather.Extensions;
using VerticalSliceWeatherAPIHandler.Weather.Services;

var builder = WebApplication.CreateBuilder(args);

// we're using user secrets in dev
// (production apps ignore local settings in favor of Azure app settings)
builder.Configuration.AddUserSecrets<Program>();

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// register dependencies here
builder.Services.AddSingleton<IWeatherService, OpenMeteoService>();

builder.Services.AddHttpClient(WeatherSliceConstants.KeyedClientName, client =>
{
    client.BaseAddress = new Uri(WeatherSliceConstants.URI);
    client.DefaultRequestHeaders.Add("Accept", "application/vnd.github.v3+json");
    client.DefaultRequestHeaders.Add("User-Agent", "DotNet11App");
    client.Timeout = TimeSpan.FromSeconds(8);
})
.AddAsKeyed(ServiceLifetime.Singleton);

var connectionString = builder.Configuration.GetConnectionString("weatherDataStore")
    ?? throw new ApplicationException("No connection string found.");

builder.Services.AddDbContext<WeatherDataContext>
    (options => options.UseNpgsql(connectionString, o => o.MaxBatchSize(WeatherSliceConstants.MaxBatchSize)));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// custom handler for mapping weather endpoints
app.MapWeatherEndpoints();

app.Run();