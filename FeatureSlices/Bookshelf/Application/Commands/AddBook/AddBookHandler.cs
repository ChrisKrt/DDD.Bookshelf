namespace Bookshelf.Application.Commands.AddBook;

using Bookshelf.Application.Ports;
using Bookshelf.Core.BookshelfAggregate;
using Microsoft.Extensions.Logging;

/// <summary>
/// Handler for the AddBookCommand (user story 1.1.1).
/// Loads the Bookshelf aggregate, invokes domain logic to add the book, and persists.
/// </summary>
public class AddBookHandler(IBookshelfRepository repository, ILogger<AddBookHandler> logger)
{
    public async Task<AddBookResponse> HandleAsync(
        AddBookCommand command,
        CancellationToken cancellationToken = default)
    {
        logger.LogDebug(
            "Adding book '{Title}' by '{Author}' to bookshelf '{BookshelfId}'",
            command.Title, command.Author, command.BookshelfId);

        var bookshelfId = BookshelfId.From(command.BookshelfId);
        var bookshelf = await repository.FindByIdAsync(bookshelfId, cancellationToken)
            ?? throw new KeyNotFoundException($"Bookshelf with ID '{command.BookshelfId}' was not found.");

        var title = BookTitle.From(command.Title);
        var author = BookAuthor.From(command.Author);
        var isbn = command.Isbn is not null ? BookIsbn.From(command.Isbn) : null;

        var book = bookshelf.AddBook(title, author, isbn);

        await repository.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Book '{BookId}' ('{Title}') added to bookshelf '{BookshelfId}'",
            book.Id, book.Title, bookshelf.Id);

        return new AddBookResponse(
            book.Id.Value,
            bookshelf.Id.Value,
            book.Title.Value,
            book.Author.Value,
            book.Isbn?.Value,
            book.AddedAt);
    }
}
