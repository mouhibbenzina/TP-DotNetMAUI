using SQLite;

namespace TP4_BookExplorer.Models;

public class Book
{
    [PrimaryKey]
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
}
