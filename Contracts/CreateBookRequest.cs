using System.ComponentModel.DataAnnotations;

namespace FirstAPI.Contracts;

/// <summary>
/// Ce que le client ENVOIE pour créer un livre.
/// Remarque : pas d'Id ! C'est le serveur qui le génère.
/// Grâce à [ApiController], si la validation échoue, ASP.NET renvoie automatiquement un 400.
/// </summary>
public sealed record CreateBookRequest
{
    [Required, StringLength(200)]
    public string Title { get; init; } = string.Empty;

    [Required, StringLength(100)]
    public string Author { get; init; } = string.Empty;

    [Range(0, 2100)]
    public int YearPublished { get; init; }
}
