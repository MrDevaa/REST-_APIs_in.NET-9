using FirstAPI.Contracts;
using FirstAPI.Models;

namespace FirstAPI.Mappings;

/// <summary>
/// Conversions entre les DTOs (Contracts) et l'entité (Models).
/// Les centraliser ici évite de les répéter partout.
/// </summary>
public static class BookMappings
{
    public static BookResponse ToResponse(this Book book) =>
        new(book.Id, book.Title, book.Author, book.YearPublished);

    public static Book ToBook(this CreateBookRequest request) => new()
    {
        Title = request.Title,
        Author = request.Author,
        YearPublished = request.YearPublished
    };

    public static Book ToBook(this UpdateBookRequest request, int id) => new()
    {
        Id = id,
        Title = request.Title,
        Author = request.Author,
        YearPublished = request.YearPublished
    };
}
