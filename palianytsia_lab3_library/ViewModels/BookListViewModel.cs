using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using palianytsia_lab3_library.Models;
using palianytsia_lab3_library.Services;
using palianytsia_lab3_library.Views;

namespace palianytsia_lab3_library.ViewModels;

public partial class BookListViewModel : BaseViewModel
{
    private readonly IBookService _bookService;
    private List<Book> _allBooks = new();

    public ObservableCollection<Book> Books { get; } = new();

    [ObservableProperty]
    string searchText = string.Empty;

    public BookListViewModel(IBookService bookService)
    {
        Title = "Library Inventory";
        _bookService = bookService;
    }

    [RelayCommand]
    async Task GetBooksAsync()
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;
            var books = await _bookService.GetBooksAsync();
            _allBooks = books;
            
            FilterBooks();
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Error", $"Unable to get books: {ex.Message}", "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    void FilterBooks()
    {
        Books.Clear();
        var filtered = string.IsNullOrWhiteSpace(SearchText) 
            ? _allBooks 
            : _allBooks.Where(b => b.Title.Contains(SearchText, StringComparison.OrdinalIgnoreCase) || 
                                  b.Author.Contains(SearchText, StringComparison.OrdinalIgnoreCase)).ToList();

        foreach (var book in filtered)
            Books.Add(book);
    }

    partial void OnSearchTextChanged(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            FilterBooks();
        }
    }

    [RelayCommand]
    async Task GoToDetailsAsync(Book? book)
    {
        if (book == null)
            await Shell.Current.GoToAsync(nameof(BookDetailPage));
        else
            await Shell.Current.GoToAsync($"{nameof(BookDetailPage)}?Id={book.Id}");
    }

    [RelayCommand]
    async Task DeleteBookAsync(Book book)
    {
        if (book == null) return;

        var result = await Shell.Current.DisplayAlert("Confirm", $"Delete '{book.Title}'?", "Yes", "No");
        if (result)
        {
            await _bookService.DeleteBookAsync(book);
            _allBooks.Remove(book);
            Books.Remove(book);
        }
    }
}

public class SearchBehavior : Behavior<SearchBar>
{
    protected override void OnAttachedTo(SearchBar bindable)
    {
        base.OnAttachedTo(bindable);
        bindable.TextChanged += OnTextChanged;
    }

    protected override void OnDetachingFrom(SearchBar bindable)
    {
        base.OnDetachingFrom(bindable);
        bindable.TextChanged -= OnTextChanged;
    }

    private void OnTextChanged(object? sender, TextChangedEventArgs e)
    {
        if (sender is SearchBar searchBar && string.IsNullOrWhiteSpace(e.NewTextValue))
        {
            searchBar.SearchCommand?.Execute(null);
        }
    }
}
