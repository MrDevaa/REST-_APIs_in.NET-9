using FirstAPI.Contracts;
using FirstAPI.Mappings;
using FirstAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace FirstAPI.Controllers;

/// <summary>
/// Le controller ne fait QUE du HTTP : lire la requête, appeler le service, choisir le bon code de réponse.
/// Aucune donnée ni logique métier ici.
///
/// "IBookService bookService" entre parenthèses = constructeur primaire (C# 12).
/// ASP.NET injecte automatiquement le service enregistré dans Program.cs (injection de dépendances).
/// </summary>
[ApiController]
[Route("api/books")] // Convention REST : nom de ressource au pluriel
[Produces("application/json")]
public sealed class BooksController(IBookService bookService) : ControllerBase
{
    // GET /api/books
    [HttpGet]
    [ProducesResponseType<IEnumerable<BookResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<BookResponse>>> GetAll(CancellationToken ct)
    {
        var books = await bookService.GetAllAsync(ct);
        return Ok(books.Select(b => b.ToResponse()));
    }

    // GET /api/books/5     (":int" = la route ne matche que si id est un entier)
    [HttpGet("{id:int}")]
    [ProducesResponseType<BookResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BookResponse>> GetById(int id, CancellationToken ct)
    {
        var book = await bookService.GetByIdAsync(id, ct);
        return book is null ? NotFound() : Ok(book.ToResponse());
    }

    // POST /api/books
    [HttpPost]
    [ProducesResponseType<BookResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<BookResponse>> Create(CreateBookRequest request, CancellationToken ct)
    {
        // Pas besoin de vérifier "request == null" ni la validation : [ApiController] le fait et renvoie 400.
        var created = await bookService.CreateAsync(request.ToBook(), ct);

        // 201 Created + header "Location: /api/books/{id}"
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created.ToResponse());
    }

    // PUT /api/books/5
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, UpdateBookRequest request, CancellationToken ct)
    {
        var updated = await bookService.UpdateAsync(request.ToBook(id), ct);
        return updated ? NoContent() : NotFound();
    }

    // DELETE /api/books/5
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var deleted = await bookService.DeleteAsync(id, ct);
        return deleted ? NoContent() : NotFound();
    }
}
