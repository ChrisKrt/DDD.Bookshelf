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

    // DbSets will be added here as entities are created
    // Example: public DbSet<Book> Books => Set<Book>();
    // Example: public DbSet<Author> Authors => Set<Author>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply entity configurations from Application layer
        // This discovers all IEntityTypeConfiguration<T> classes in the Bookshelf.Application assembly
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(Application.ApplicationServiceRegistration).Assembly);
    }
}
