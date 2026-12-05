using System.Text.Json;
using TP4_BookExplorer.Models;

namespace TP4_BookExplorer.Services;

public class BookService
{
    readonly HttpClient _client = new() { Timeout = TimeSpan.FromSeconds(10) };

    public async Task<List<Book>> GetBooksAsync()
    {
        var json = await _client.GetStringAsync("https://example-data.draftbit.com/books?_limit=30");
        using var doc = JsonDocument.Parse(json);
        var list = new List<Book>();
        foreach (var e in doc.RootElement.EnumerateArray())
        {
            list.Add(new Book
            {
                Id = e.TryGetProperty("id", out var id) ? id.GetInt32() : 0,
                Title = Str(e, "title"),
                Author = Str(e, "authors"),
                Description = Str(e, "description"),
                ImageUrl = Str(e, "image_url"),
            });
        }
        return list;
    }

    static string Str(JsonElement e, string name)
        => e.TryGetProperty(name, out var p) && p.ValueKind == JsonValueKind.String ? p.GetString() ?? "" : "";

    // Données de secours en mode hors ligne
    public static List<Book> SampleBooks() => new()
    {
        new Book { Id = 1, Title = "Clean Code", Author = "Robert C. Martin", Description = "Guide des bonnes pratiques de programmation." },
        new Book { Id = 2, Title = "The Pragmatic Programmer", Author = "Andrew Hunt, David Thomas", Description = "Conseils pour devenir un développeur efficace." },
        new Book { Id = 3, Title = "C# in Depth", Author = "Jon Skeet", Description = "Approfondissement du langage C#." },
    };
}
