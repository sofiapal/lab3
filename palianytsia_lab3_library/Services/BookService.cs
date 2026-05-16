using palianytsia_lab3_library.Models;
using SQLite;

namespace palianytsia_lab3_library.Services;

public class BookService : IBookService
{
    private SQLiteAsyncConnection? _database;

    private async Task Init()
    {
        if (_database is not null)
            return;

        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "Library.db3");
        _database = new SQLiteAsyncConnection(dbPath);
        await _database.CreateTableAsync<Book>();

        // Seed data for demo
        if (await _database.Table<Book>().CountAsync() == 0)
        {
            await _database.InsertAllAsync(new List<Book>
            {
                new() { Title = "1984", Author = "George Orwell", Year = 1949, Genre = "Dystopian", Status = "Available", Rating = 5 },
                new() { Title = "The Great Gatsby", Author = "F. Scott Fitzgerald", Year = 1925, Genre = "Classic", Status = "Borrowed", Rating = 4 },
                new() { Title = "Brave New World", Author = "Aldous Huxley", Year = 1932, Genre = "Dystopian", Status = "Available", Rating = 4 }
            });
        }
    }

    public async Task<List<Book>> GetBooksAsync()
    {
        await Init();
        return await _database!.Table<Book>().ToListAsync();
    }

    public async Task<Book> GetBookAsync(int id)
    {
        await Init();
        return await _database!.Table<Book>().Where(i => i.Id == id).FirstOrDefaultAsync();
    }

    public async Task<int> SaveBookAsync(Book book)
    {
        await Init();
        if (book.Id != 0)
            return await _database!.UpdateAsync(book);
        else
            return await _database!.InsertAsync(book);
    }

    public async Task<int> DeleteBookAsync(Book book)
    {
        await Init();
        return await _database!.DeleteAsync(book);
    }
}
