using SQLite;

namespace TP3_NotesSQLite;

public class NoteDatabase
{
    readonly SQLiteAsyncConnection _database;

    public NoteDatabase(string dbPath)
    {
        _database = new SQLiteAsyncConnection(dbPath);
        _database.CreateTableAsync<Note>().Wait();
    }

    public Task<List<Note>> GetNotesAsync() => _database.Table<Note>().ToListAsync();

    public Task<Note> GetNoteAsync(int id)
        => _database.Table<Note>().Where(i => i.ID == id).FirstOrDefaultAsync();

    public Task<int> SaveNoteAsync(Note note)
        => note.ID != 0 ? _database.UpdateAsync(note) : _database.InsertAsync(note);

    public Task<int> DeleteNoteAsync(Note note) => _database.DeleteAsync(note);

    // Singleton : une seule connexion ouverte pendant toute l'exécution
    static NoteDatabase? _instance;
    public static NoteDatabase Instance
        => _instance ??= new NoteDatabase(Path.Combine(FileSystem.AppDataDirectory, "Notes.db3"));
}
