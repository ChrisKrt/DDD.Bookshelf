namespace Bookshelf.Infrastructure.Repositories;

using Bookshelf.Application.Ports;
using Bookshelf.Core.BookshelfAggregate;
using Bookshelf.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// EF Core implementation of the IBookshelfRepository port.
/// Adapter in the Infrastructure layer that accesses the database.
/// </summary>
public class BookshelfRepository(BookshelfDbContext dbContext) : IBookshelfRepository
{
    public async Task<Core.BookshelfAggregate.Bookshelf?> FindByIdAsync(
        BookshelfId id,
        CancellationToken cancellationToken = default)
    {
        return await dbContext.Bookshelves
            .Include(b => b.Books)
            .FirstOrDefaultAsync(b => b.Id == id, cancellationToken);
    }

    public async Task AddAsync(
        Core.BookshelfAggregate.Bookshelf bookshelf,
        CancellationToken cancellationToken = default)
    {
        await dbContext.Bookshelves.AddAsync(bookshelf, cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return dbContext.SaveChangesAsync(cancellationToken);
    }
}
