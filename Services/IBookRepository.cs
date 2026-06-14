using BooksCatalog.Domain;

namespace BooksCatalog.Services;

public interface IBookRepository
{
    IReadOnlyCollection<Book> GetAll();
    Book? GetById(Guid id);
    Book Create(string title, string author, int year);
}