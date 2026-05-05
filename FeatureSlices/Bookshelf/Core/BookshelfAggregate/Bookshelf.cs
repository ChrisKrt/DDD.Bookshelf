namespace Bookshelf.Core.BookshelfAggregate;

/// <summary>
/// Aggregate root representing a Bookshelf.
/// Owns a collection of Book entities and enforces domain invariants.
/// </summary>
public class Bookshelf
{
    private readonly List<Book> _books = [];

    public BookshelfId Id { get; private set; }
    public BookshelfName Name { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public IReadOnlyCollection<Book> Books => _books.AsReadOnly();

    // EF Core requires a parameterless constructor
    private Bookshelf() { Id = default!; Name = default!; }

    private Bookshelf(BookshelfId id, BookshelfName name, DateTimeOffset createdAt)
    {
        Id = id;
        Name = name;
        CreatedAt = createdAt;
    }

    public static Bookshelf Create(BookshelfName name)
    {
        return new Bookshelf(BookshelfId.New(), name, DateTimeOffset.UtcNow);
    }

    /// <summary>
    /// Adds a book to the bookshelf.
    /// Enforces the invariant that a book with the same ISBN cannot be added twice.
    /// </summary>
    /// <param name="title">Title of the book.</param>
    /// <param name="author">Author of the book.</param>
    /// <param name="isbn">Optional ISBN of the book.</param>
    /// <returns>The newly created Book entity.</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when a book with the same ISBN already exists in the bookshelf.
    /// </exception>
    public Book AddBook(BookTitle title, BookAuthor author, BookIsbn? isbn)
    {
        if (isbn is not null && _books.Any(b => b.Isbn == isbn))
            throw new InvalidOperationException(
                $"A book with ISBN '{isbn}' already exists in this bookshelf.");

        var book = Book.Create(Id, title, author, isbn);
        _books.Add(book);
        return book;
    }
}
