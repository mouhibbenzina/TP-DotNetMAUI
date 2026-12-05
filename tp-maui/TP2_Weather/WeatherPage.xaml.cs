namespace TP2_Weather;

public partial class WeatherPage : ContentPage
{
    public WeatherPage()
    {
        InitializeComponent();
        BindingContext = new Weather();
    }

    async void OnGetWeatherClicked(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(cityEntry.Text)) return;
        try
        {
            var weather = await Core.GetWeather(cityEntry.Text.Trim());
            if (weather != null) BindingContext = weather;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Erreur", "Impossible de récupérer la météo (réseau / clé API) :\n" + ex.Message, "OK");
        }
    }
}
