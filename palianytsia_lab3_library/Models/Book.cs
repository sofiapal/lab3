using SQLite;

namespace palianytsia_lab3_library.Models;

public class Book
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull]
    public string Title { get; set; } = string.Empty;

    [NotNull]
    public string Author { get; set; } = string.Empty;

    public string ISBN { get; set; } = string.Empty;

    public int Year { get; set; }

    public string Genre { get; set; } = string.Empty;

    public string Status { get; set; } = "Available"; // Available, Borrowed, Lost, Reserved

    public int Rating { get; set; } // 1-5 stars

    // Helper for UI
    [Ignore]
    public string DisplayInfo => $"{Author} - {Year}";
}
