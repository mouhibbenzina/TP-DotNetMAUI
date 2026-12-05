using System.Windows.Input;
using TP4_BookExplorer.Models;
using TP4_BookExplorer.Services;

namespace TP4_BookExplorer.ViewModels;

[QueryProperty(nameof(Book), "Book")]
public class BookDetailViewModel : BaseViewModel
{
    Book? book;
    public Book? Book
    {
        get => book;
        set { book = value; OnPropertyChanged(); }
    }

    public ICommand AddFavoriteCommand { get; }

    public BookDetailViewModel()
    {
        AddFavoriteCommand = new Command(async () => await AddFavorite());
    }

    async Task AddFavorite()
    {
        if (Book == null) return;
        await FavoritesService.Instance.AddFavoriteAsync(Book);
        await Shell.Current.DisplayAlert("Favoris", "Livre ajouté aux favoris.", "OK");
    }
}
