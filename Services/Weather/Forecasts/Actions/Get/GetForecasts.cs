using ForecastModel = BlazorApp.Services.Weather.Forecasts.Forecast.Types.Forecast;

namespace BlazorApp.Services.Weather.Forecasts.Actions.Get;

public static class GetForecasts
{
    public static ForecastModel[] Execute()
    {
        // Example: return an array with a single dummy forecast
        return new[]
        {
            new ForecastModel(DateOnly.FromDateTime(DateTime.Now), 25, "Sunny"),
            new ForecastModel(DateOnly.FromDateTime(DateTime.Now), 27, "Sunny"),
            new ForecastModel(DateOnly.FromDateTime(DateTime.Now), 23, "Sunny"),
            new ForecastModel(DateOnly.FromDateTime(DateTime.Now), 29, "Wet"),
        };
    }
}

