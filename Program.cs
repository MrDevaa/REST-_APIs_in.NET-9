using FirstAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// ─── 1. Enregistrement des services (injection de dépendances) ───────────────
builder.Services.AddControllers();
builder.Services.AddOpenApi();       // Génère la doc OpenAPI : /openapi/v1.json
builder.Services.AddProblemDetails(); // Erreurs au format standard RFC 9457 (JSON)

// Singleton : une seule instance partagée, sinon les données en mémoire seraient perdues à chaque requête.
// (Avec EF Core plus tard, tu utiliseras AddScoped : une instance par requête HTTP.)
builder.Services.AddSingleton<IBookService, InMemoryBookService>();

var app = builder.Build();

// ─── 2. Pipeline HTTP (middlewares, exécutés dans l'ordre) ───────────────────
app.UseExceptionHandler(); // Une exception non gérée devient une réponse 500 propre (ProblemDetails)
app.UseStatusCodePages();  // Les 404/400 vides reçoivent aussi un corps ProblemDetails

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
