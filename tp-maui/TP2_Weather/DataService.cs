using System.Text.Json;

namespace TP2_Weather;

public class DataService
{
    static readonly HttpClient client = new();

    public static async Task<JsonDocument?> GetDataFromServiceAsync(string queryString)
    {
        var response = await client.GetAsync(queryString);
        response.EnsureSuccessStatusCode();
        var json = await response.Content.ReadAsStringAsync();
        return JsonDocument.Parse(json);
    }
}
