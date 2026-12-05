using System.Globalization;

namespace TP2_Weather;

public class Core
{
    // Clé gratuite : https://openweathermap.org/appid
    const string Key = "be3259e4959dfecf271ecef03bc82478";

    public static async Task<Weather?> GetWeather(string city)
    {
        string queryString =
            $"https://api.openweathermap.org/data/2.5/weather?q={Uri.EscapeDataString(city)}&appid={Key}&units=metric";

        using var doc = await DataService.GetDataFromServiceAsync(queryString).ConfigureAwait(false);
        if (doc == null) return null;
        var r = doc.RootElement;
        if (!r.TryGetProperty("weather", out var w)) return null;

        var inv = CultureInfo.InvariantCulture;
        return new Weather
        {
            Title = r.GetProperty("name").GetString() ?? " ",
            Temperature = r.GetProperty("main").GetProperty("temp").GetDouble().ToString("0.#", inv) + " °C",
            Wind = r.GetProperty("wind").GetProperty("speed").GetDouble().ToString("0.#", inv) + " m/s",
            Humidity = r.GetProperty("main").GetProperty("humidity").GetDouble().ToString("0.#", inv) + " %",
            Visibility = w[0].GetProperty("main").GetString() ?? " ",
            Sunrise = DateTimeOffset.FromUnixTimeSeconds(r.GetProperty("sys").GetProperty("sunrise").GetInt64())
                        .ToLocalTime().ToString("HH:mm"),
            Sunset = DateTimeOffset.FromUnixTimeSeconds(r.GetProperty("sys").GetProperty("sunset").GetInt64())
                        .ToLocalTime().ToString("HH:mm"),
        };
    }
}
