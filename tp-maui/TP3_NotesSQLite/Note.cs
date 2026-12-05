using SQLite;

namespace TP3_NotesSQLite;

public class Note
{
    [PrimaryKey, AutoIncrement]
    public int ID { get; set; }
    public string Text { get; set; } = string.Empty;
    public DateTime Date { get; set; }
}
