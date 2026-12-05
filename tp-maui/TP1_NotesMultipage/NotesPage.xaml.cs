namespace TP1_NotesMultipage;

public partial class NotesPage : ContentPage
{
    public static string FolderPath { get; } = Path.Combine(FileSystem.AppDataDirectory, "tp1");

    public NotesPage()
    {
        InitializeComponent();
        Directory.CreateDirectory(FolderPath);
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        var notes = Directory.EnumerateFiles(FolderPath, "*.notes.txt")
            .Select(f => new Note
            {
                Filename = f,
                Text = File.ReadAllText(f),
                Date = File.GetCreationTime(f)
            })
            .OrderBy(n => n.Date)
            .ToList();
        collectionView.ItemsSource = notes;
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
