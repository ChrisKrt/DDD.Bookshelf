namespace Bookshelf.Core.BookshelfAggregate;

/// <summary>
/// Entity representing a Book within the Bookshelf aggregate.
/// Books are owned by a Bookshelf and cannot exist outside of one.
/// </summary>
public class Book
{
    public BookId Id { get; private set; }
    public BookshelfId BookshelfId { get; private set; }
    public BookTitle Title { get; private set; }
    public BookAuthor Author { get; private set; }
    public BookIsbn? Isbn { get; private set; }
    public DateTimeOffset AddedAt { get; private set; }

    // EF Core requires a parameterless constructor
    private Book() { Id = default!; BookshelfId = default!; Title = default!; Author = default!; }

    private Book(BookId id, BookshelfId bookshelfId, BookTitle title, BookAuthor author, BookIsbn? isbn, DateTimeOffset addedAt)
    {
        Id = id;
        BookshelfId = bookshelfId;
        Title = title;
        Author = author;
        Isbn = isbn;
        AddedAt = addedAt;
    }

    internal static Book Create(BookshelfId bookshelfId, BookTitle title, BookAuthor author, BookIsbn? isbn)
    {
        return new Book(BookId.New(), bookshelfId, title, author, isbn, DateTimeOffset.UtcNow);
    }
}
