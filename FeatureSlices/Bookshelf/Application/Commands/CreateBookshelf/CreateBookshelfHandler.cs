namespace Bookshelf.Application.Commands.CreateBookshelf;

using Bookshelf.Application.Ports;
using Bookshelf.Core.BookshelfAggregate;
using Microsoft.Extensions.Logging;

/// <summary>
/// Handler for the CreateBookshelfCommand.
/// Creates a new Bookshelf aggregate and persists it.
/// </summary>
public class CreateBookshelfHandler(IBookshelfRepository repository, ILogger<CreateBookshelfHandler> logger)
{
    public async Task<CreateBookshelfResponse> HandleAsync(
        CreateBookshelfCommand command,
        CancellationToken cancellationToken = default)
    {
        logger.LogDebug("Creating bookshelf with name '{Name}'", command.Name);

        var name = BookshelfName.From(command.Name);
        var bookshelf = Bookshelf.Create(name);

        await repository.AddAsync(bookshelf, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Bookshelf '{BookshelfId}' created with name '{Name}'",
            bookshelf.Id, bookshelf.Name);

        return new CreateBookshelfResponse(bookshelf.Id.Value, bookshelf.Name.Value, bookshelf.CreatedAt);
    }
}
