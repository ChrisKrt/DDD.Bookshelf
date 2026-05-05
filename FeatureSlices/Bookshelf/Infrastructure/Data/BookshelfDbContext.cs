namespace Bookshelf.Infrastructure.Data;

using Microsoft.EntityFrameworkCore;

/// <summary>
/// DbContext for Bookshelf domain.
/// Located in Infrastructure layer (adapter) but loads entity configurations from Application layer.
/// </summary>
public class BookshelfDbContext : DbContext
{
    public BookshelfDbContext(DbContextOptions<BookshelfDbContext> options)
        : base(options)
    {
    }

    public DbSet<Core.BookshelfAggregate.Bookshelf> Bookshelves => Set<Core.BookshelfAggregate.Bookshelf>();
    public DbSet<Core.BookshelfAggregate.Book> Books => Set<Core.BookshelfAggregate.Book>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply entity configurations from Application layer
        // This discovers all IEntityTypeConfiguration<T> classes in the Bookshelf.Application assembly
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(Application.ApplicationServiceRegistration).Assembly);
    }
}
