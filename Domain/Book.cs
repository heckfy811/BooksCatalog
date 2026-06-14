namespace BooksCatalog.Domain;

public sealed record Book(Guid Id, string Title, string Author, int Year);