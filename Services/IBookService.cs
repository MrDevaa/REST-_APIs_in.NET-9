using FirstAPI.Models;

namespace FirstAPI.Services;

/// <summary>
/// Le "contrat" du service. Le controller dépend de cette interface, pas de l'implémentation :
/// demain tu pourras remplacer la version en mémoire par une vraie base de données (EF Core)
/// sans toucher une seule ligne du controller.
///
/// Les méthodes sont async (Task) dès maintenant, car une base de données le sera.
/// </summary>
public interface IBookService
{
    Task<IReadOnlyList<Book>> GetAllAsync(CancellationToken ct = default);
    Task<Book?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Book> CreateAsync(Book book, CancellationToken ct = default);
    Task<bool> UpdateAsync(Book book, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}
