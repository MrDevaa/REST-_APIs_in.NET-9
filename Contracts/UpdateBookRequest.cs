using System.ComponentModel.DataAnnotations;

namespace FirstAPI.Contracts;

/// <summary>
/// Ce que le client ENVOIE pour modifier un livre.
/// Pas d'Id non plus : l'Id vient de l'URL (PUT /api/books/5), on ne peut pas le changer.
/// </summary>
public sealed record UpdateBookRequest
{
    [Required, StringLength(200)]
    public string Title { get; init; } = string.Empty;

    [Required, StringLength(100)]
    public string Author { get; init; } = string.Empty;

    [Range(0, 2100)]
    public int YearPublished { get; init; }
}
