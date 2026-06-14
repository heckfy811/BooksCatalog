namespace BooksCatalog.Domain;

public sealed record CreateBookRequest(string Title, string Author, int Year);