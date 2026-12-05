using TP4_BookExplorer.Models;
using TP4_BookExplorer.Services;

namespace TP4_BookExplorer.Views;

public partial class FavoritesPage : ContentPage
{
    public FavoritesPage() => InitializeComponent();

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await Reload();
    }

    async Task Reload()
        => FavoritesView.ItemsSource = await FavoritesService.Instance.GetFavoritesAsync();

    async void OnRemoveClicked(object? sender, EventArgs e)
    {
        if ((sender as Button)?.BindingContext is Book book)
        {
            await FavoritesService.Instance.RemoveFavoriteAsync(book);
            await Reload();
        }
    }
}
