using palianytsia_lab3_library.Views;

namespace palianytsia_lab3_library;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(nameof(BookDetailPage), typeof(BookDetailPage));
    }
}