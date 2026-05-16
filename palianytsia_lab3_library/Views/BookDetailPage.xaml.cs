using palianytsia_lab3_library.ViewModels;

namespace palianytsia_lab3_library.Views;

public partial class BookDetailPage : ContentPage
{
    public BookDetailPage(BookDetailViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
