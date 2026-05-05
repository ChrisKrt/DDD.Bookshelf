namespace Bookshelf.Application.Commands.AddBook;

/// <summary>
/// Response returned after successfully adding a Book to a Bookshelf.
/// </summary>
/// <param name="BookId">The unique identifier of the added book.</param>
/// <param name="BookshelfId">The ID of the bookshelf the book was added to.</param>
/// <param name="Title">The title of the book.</param>
/// <param name="Author">The author of the book.</param>
/// <param name="Isbn">The ISBN of the book, if provided.</param>
/// <param name="AddedAt">Timestamp when the book was added.</param>
public record AddBookResponse(
    Guid BookId,
    Guid BookshelfId,
    string Title,
    string Author,
    string? Isbn,
    DateTimeOffset AddedAt);
