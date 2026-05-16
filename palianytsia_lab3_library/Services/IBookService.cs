using palianytsia_lab3_library.Models;

namespace palianytsia_lab3_library.Services;

public interface IBookService
{
    Task<List<Book>> GetBooksAsync();
    Task<Book> GetBookAsync(int id);
    Task<int> SaveBookAsync(Book book);
    Task<int> DeleteBookAsync(Book book);
}
