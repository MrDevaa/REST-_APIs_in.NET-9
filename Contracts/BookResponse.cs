namespace FirstAPI.Contracts;

/// <summary>Ce que l'API RENVOIE au client.</summary>
public sealed record BookResponse(int Id, string Title, string Author, int YearPublished);
