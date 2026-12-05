namespace TP3_NotesSQLite;

public partial class NoteEntryPage : ContentPage
{
    public NoteEntryPage() => InitializeComponent();

    async void OnSaveButtonClicked(object? sender, EventArgs e)
    {
        var note = (Note)BindingContext;
        note.Date = DateTime.UtcNow;
        await NoteDatabase.Instance.SaveNoteAsync(note);
        await Navigation.PopAsync();
    }

    async void OnDeleteButtonClicked(object? sender, EventArgs e)
    {
        var note = (Note)BindingContext;
        await NoteDatabase.Instance.DeleteNoteAsync(note);
        await Navigation.PopAsync();
    }
}
