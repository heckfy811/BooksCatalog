using System.Collections.Concurrent;
using BooksCatalog.Domain;

namespace BooksCatalog.Services;

public sealed class InMemoryBookRepository : IBookRepository
{
    private readonly ConcurrentDictionary<Guid, Book> _books = new();

    public IReadOnlyCollection<Book> GetAll()
        => _books.Values.OrderBy(b => b.Title, StringComparer.OrdinalIgnoreCase).ToArray();

    public Book? GetById(Guid id)
        => _books.TryGetValue(id, out var book) ? book : null;

    public Book Create(string title, string author, int year)
    {
        var id = Guid.NewGuid();
        var book = new Book(id, title, author, year);
        _books[id] = book;
        return book;
    }
}