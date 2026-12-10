namespace FirstAPI.Models;

/// <summary>
/// L'entité "métier" : c'est la représentation INTERNE d'un livre.
/// Elle n'est jamais envoyée ou reçue directement par l'API (on utilise les DTOs dans Contracts/).
/// </summary>
public sealed class Book
{
    public int Id { get; init; }
    public required string Title { get; init; }
    public required string Author { get; init; }
    public int YearPublished { get; init; }
}
