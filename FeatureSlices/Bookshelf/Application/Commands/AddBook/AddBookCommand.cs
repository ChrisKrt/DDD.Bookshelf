namespace Bookshelf.Application.Commands.AddBook;

/// <summary>
/// Command to add a book to an existing Bookshelf.
/// This is user story 1.1.1: As a user, I want to add a book to my bookshelf.
/// </summary>
/// <param name="BookshelfId">The ID of the bookshelf to add the book to.</param>
/// <param name="Title">The title of the book.</param>
/// <param name="Author">The author of the book.</param>
/// <param name="Isbn">Optional ISBN of the book (ISBN-10 or ISBN-13).</param>
public record AddBookCommand(Guid BookshelfId, string Title, string Author, string? Isbn);
