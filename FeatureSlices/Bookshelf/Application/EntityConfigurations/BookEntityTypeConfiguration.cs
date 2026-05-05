namespace Bookshelf.Application.EntityConfigurations;

using Bookshelf.Core.BookshelfAggregate;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

/// <summary>
/// EF Core entity type configuration for the Book entity within the Bookshelf aggregate.
/// Located in Application layer to keep data access logic close to the domain model.
/// </summary>
public class BookEntityTypeConfiguration : IEntityTypeConfiguration<Book>
{
    public void Configure(EntityTypeBuilder<Book> builder)
    {
        builder.ToTable("Books");

        builder.HasKey(b => b.Id);

        builder.Property(b => b.Id)
            .HasConversion(id => id.Value, value => BookId.From(value))
            .ValueGeneratedNever();

        builder.Property(b => b.BookshelfId)
            .HasConversion(id => id.Value, value => BookshelfId.From(value))
            .IsRequired();

        builder.OwnsOne(b => b.Title, title =>
        {
            title.Property(t => t.Value)
                .HasColumnName("Title")
                .HasMaxLength(500)
                .IsRequired();
        });

        builder.OwnsOne(b => b.Author, author =>
        {
            author.Property(a => a.Value)
                .HasColumnName("Author")
                .HasMaxLength(200)
                .IsRequired();
        });

        builder.OwnsOne(b => b.Isbn, isbn =>
        {
            isbn.Property(i => i.Value)
                .HasColumnName("Isbn")
                .HasMaxLength(13);
        });

        builder.Property(b => b.AddedAt)
            .IsRequired();
    }
}
