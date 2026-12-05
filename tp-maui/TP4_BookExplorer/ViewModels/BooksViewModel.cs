using System.Collections.ObjectModel;
using System.Windows.Input;
using TP4_BookExplorer.Models;
using TP4_BookExplorer.Services;
using TP4_BookExplorer.Views;

namespace TP4_BookExplorer.ViewModels;

public class BooksViewModel : BaseViewModel
{
    readonly BookService _service = new();

    public ObservableCollection<Book> Books { get; } = new();
    public ICommand LoadBooksCommand { get; }
    public ICommand SelectBookCommand { get; }

    public BooksViewModel()
    {
        LoadBooksCommand = new Command(async () => await ExecuteLoadBooks());
        SelectBookCommand = new Command<Book>(async b => await OpenDetail(b));
    }

    async Task OpenDetail(Book? book)
    {
        if (book == null) return;
        await Shell.Current.GoToAsync(nameof(BookDetailPage),
            new Dictionary<string, object> { ["Book"] = book });
    }

    async Task ExecuteLoadBooks()
    {
        if (IsBusy) return;
        try
        {
            IsBusy = true;
            Books.Clear();
            List<Book> list;
            try { list = await _service.GetBooksAsync(); }
            catch { list = BookService.SampleBooks(); } // hors ligne
            foreach (var b in list) Books.Add(b);
        }
        finally { IsBusy = false; }
    }
}
