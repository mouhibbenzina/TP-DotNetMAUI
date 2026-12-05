using SQLite;
using TP4_BookExplorer.Models;

namespace TP4_BookExplorer.Services;

public class FavoritesService
{
    readonly SQLiteAsyncConnection _db;

    public FavoritesService(string dbPath)
    {
        _db = new SQLiteAsyncConnection(dbPath);
        _db.CreateTableAsync<Book>().Wait();
    }

    public Task<int> AddFavoriteAsync(Book book) => _db.InsertOrReplaceAsync(book);
    public Task<List<Book>> GetFavoritesAsync() => _db.Table<Book>().ToListAsync();
    public Task<int> RemoveFavoriteAsync(Book book) => _db.DeleteAsync(book);

    static FavoritesService? _instance;
    public static FavoritesService Instance
        => _instance ??= new FavoritesService(Path.Combine(FileSystem.AppDataDirectory, "favorites.db3"));
}
