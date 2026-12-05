namespace TP3_NotesSQLite;

public partial class NotesPage : ContentPage
{
    public NotesPage() => InitializeComponent();

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        collectionView.ItemsSource = await NoteDatabase.Instance.GetNotesAsync();
    }

    async void OnNoteAddedClicked(object? sender, EventArgs e)
        => await Navigation.PushAsync(new NoteEntryPage { BindingContext = new Note() });

    async void OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Note note)
        {
            collectionView.SelectedItem = null;
            await Navigation.PushAsync(new NoteEntryPage { BindingContext = note });
        }
    }
}
