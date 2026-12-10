using System.Collections.Concurrent;
using FirstAPI.Models;

namespace FirstAPI.Services;

/// <summary>
/// Implémentation qui stocke les livres en mémoire (perdus au redémarrage).
/// Enregistrée en Singleton dans Program.cs : une seule instance pour toute l'application.
/// </summary>
public sealed class InMemoryBookService : IBookService
{
    // ConcurrentDictionary est thread-safe, contrairement à List<T>.
    // Important car plusieurs requêtes HTTP peuvent arriver en même temps.
    private readonly ConcurrentDictionary<int, Book> _books = new();
    private int _lastId;

    public InMemoryBookService()
    {
        Seed("1984", "George Orwell", 1949);
        Seed("To Kill a Mockingbird", "Harper Lee", 1960);
        Seed("The Great Gatsby", "F. Scott Fitzgerald", 1925);
        Seed("Pride and Prejudice", "Jane Austen", 1813);
        Seed("The Catcher in the Rye", "J.D. Salinger", 1951);
    }

    public Task<IReadOnlyList<Book>> GetAllAsync(CancellationToken ct = default)
    {
        IReadOnlyList<Book> books = _books.Values.OrderBy(b => b.Id).ToList();
        return Task.FromResult(books);
    }

    public Task<Book?> GetByIdAsync(int id, CancellationToken ct = default) =>
        Task.FromResult(_books.GetValueOrDefault(id));

    public Task<Book> CreateAsync(Book book, CancellationToken ct = default)
    {
        // Le serveur génère l'Id (Interlocked = incrément thread-safe).
        var created = new Book
        {
            Id = Interlocked.Increment(ref _lastId),
            Title = book.Title,
            Author = book.Author,
            YearPublished = book.YearPublished
        };
        _books[created.Id] = created;
        return Task.FromResult(created);
    }

    public Task<bool> UpdateAsync(Book book, CancellationToken ct = default)
    {
        if (!_books.TryGetValue(book.Id, out var existing))
            return Task.FromResult(false);

        // Remplace seulement si personne ne l'a modifié entre-temps.
        return Task.FromResult(_books.TryUpdate(book.Id, book, existing));
    }

    public Task<bool> DeleteAsync(int id, CancellationToken ct = default) =>
        Task.FromResult(_books.TryRemove(id, out _));

    private void Seed(string title, string author, int year) =>
        CreateAsync(new Book { Title = title, Author = author, YearPublished = year });
}
