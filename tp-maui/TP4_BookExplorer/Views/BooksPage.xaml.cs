using TP4_BookExplorer.Models;
using TP4_BookExplorer.ViewModels;

namespace TP4_BookExplorer.Views;

public partial class BooksPage : ContentPage
{
    readonly BooksViewModel _vm;

    public BooksPage()
    {
        InitializeComponent();
        _vm = (BooksViewModel)BindingContext;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (_vm.Books.Count == 0)
            _vm.LoadBooksCommand.Execute(null);
    }

    void OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Book book)
        {
            booksView.SelectedItem = null;
            _vm.SelectBookCommand.Execute(book);
        }
    }
}
