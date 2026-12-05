namespace TP1_NotesMultipage;

public partial class NoteEntryPage : ContentPage
{
    public NoteEntryPage() => InitializeComponent();

    async void OnSaveButtonClicked(object? sender, EventArgs e)
    {
        var note = (Note)BindingContext;
        if (string.IsNullOrWhiteSpace(note.Filename))
        {
            var filename = Path.Combine(NotesPage.FolderPath, $"{Path.GetRandomFileName()}.notes.txt");
            File.WriteAllText(filename, note.Text ?? string.Empty);
        }
        else
        {
            File.WriteAllText(note.Filename, note.Text ?? string.Empty);
        }
        await Navigation.PopAsync();
    }

    async void OnDeleteButtonClicked(object? sender, EventArgs e)
    {
        var note = (Note)BindingContext;
        if (!string.IsNullOrEmpty(note.Filename) && File.Exists(note.Filename))
            File.Delete(note.Filename);
        await Navigation.PopAsync();
    }
}
