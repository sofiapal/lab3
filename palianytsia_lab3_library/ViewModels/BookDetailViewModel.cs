using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using palianytsia_lab3_library.Models;
using palianytsia_lab3_library.Services;

namespace palianytsia_lab3_library.ViewModels;

[QueryProperty(nameof(Id), "Id")]
public partial class BookDetailViewModel : BaseViewModel
{
    private readonly IBookService _bookService;

    [ObservableProperty]
    int id;

    [ObservableProperty]
    string bookTitle = string.Empty;

    [ObservableProperty]
    string author = string.Empty;

    [ObservableProperty]
    string isbn = string.Empty;

    [ObservableProperty]
    int year = DateTime.Now.Year;

    [ObservableProperty]
    string genre = string.Empty;

    [ObservableProperty]
    string status = "Available";

    [ObservableProperty]
    int rating = 3;

    public List<string> StatusOptions { get; } = new() { "Available", "Borrowed", "Lost", "Reserved" };

    public BookDetailViewModel(IBookService bookService)
    {
        _bookService = bookService;
    }

    async partial void OnIdChanged(int value)
    {
        if (value <= 0) return;

        var book = await _bookService.GetBookAsync(value);
        if (book != null)
        {
            BookTitle = book.Title;
            Author = book.Author;
            Isbn = book.ISBN;
            Year = book.Year;
            Genre = book.Genre;
            Status = book.Status;
            Rating = book.Rating;
            Title = $"Edit {book.Title}";
        }
    }

    [RelayCommand]
    async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(BookTitle) || string.IsNullOrWhiteSpace(Author))
        {
            await Shell.Current.DisplayAlert("Validation Error", "Title and Author are required.", "OK");
            return;
        }

        if (Year > DateTime.Now.Year + 1)
        {
            await Shell.Current.DisplayAlert("Validation Error", "Invalid publication year.", "OK");
            return;
        }

        var book = new Book
        {
            Id = Id,
            Title = BookTitle,
            Author = Author,
            ISBN = Isbn,
            Year = Year,
            Genre = Genre,
            Status = Status,
            Rating = Rating
        };

        try
        {
            await _bookService.SaveBookAsync(book);
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Error", $"Failed to save book: {ex.Message}", "OK");
        }
    }

    [RelayCommand]
    async Task CancelAsync()
    {
        await Shell.Current.GoToAsync("..");
    }
}
