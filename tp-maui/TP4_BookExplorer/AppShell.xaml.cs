using TP4_BookExplorer.Views;

namespace TP4_BookExplorer;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute(nameof(BookDetailPage), typeof(BookDetailPage));
    }
}
