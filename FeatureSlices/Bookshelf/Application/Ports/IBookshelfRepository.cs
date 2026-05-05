namespace Bookshelf.Application.Ports;

using Bookshelf.Core.BookshelfAggregate;

/// <summary>
/// Port (interface) for accessing Bookshelf aggregates.
/// Implemented by Infrastructure adapters.
/// </summary>
public interface IBookshelfRepository
{
    Task<Bookshelf?> FindByIdAsync(BookshelfId id, CancellationToken cancellationToken = default);
    Task AddAsync(Bookshelf bookshelf, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
