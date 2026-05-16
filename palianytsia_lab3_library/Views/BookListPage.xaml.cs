using palianytsia_lab3_library.ViewModels;

namespace palianytsia_lab3_library.Views;

public partial class BookListPage : ContentPage
{
    private readonly BookListViewModel _viewModel;

    public BookListPage(BookListViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.GetBooksCommand.ExecuteAsync(null);
    }
}
