using BooksCatalog.Domain;
using BooksCatalog.Errors;
using BooksCatalog.Middlewares;
using BooksCatalog.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IBookRepository, InMemoryBookRepository>();

var app = builder.Build();

app.UseMiddleware<RequestIdMiddleware>();
app.UseMiddleware<TimingAndLogMiddleware>();
app.UseMiddleware<ErrorHandlingMiddleware>();

// GET /api/books
app.MapGet("/api/books", (IBookRepository repo) =>
{
    return Results.Ok(repo.GetAll());
});

// GET /api/books/{id}
app.MapGet("/api/books/{id:guid}", (Guid id, IBookRepository repo) =>
{
    var book = repo.GetById(id);
    if (book is null)
        throw new NotFoundException("Книга не найдена");
    return Results.Ok(book);
});

// POST /api/books
app.MapPost("/api/books", (HttpContext ctx, CreateBookRequest request, IBookRepository repo) =>
{
    // Валидация
    if (string.IsNullOrWhiteSpace(request.Title))
        throw new ValidationException("Название книги не может быть пустым");
    if (string.IsNullOrWhiteSpace(request.Author))
        throw new ValidationException("Автор книги не может быть пустым");
    if (request.Year > DateTime.UtcNow.Year)
        throw new ValidationException("Год издания не может быть в будущем");

    var created = repo.Create(request.Title.Trim(), request.Author ?? "", request.Year);
    var location = $"/api/books/{created.Id}";
    ctx.Response.Headers.Location = location;
    return Results.Created(location, created);
});

app.Run();

// Для тестов
public partial class Program { }