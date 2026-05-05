namespace Bookshelf.Application.EntityConfigurations;

using Bookshelf.Core.BookshelfAggregate;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

/// <summary>
/// EF Core entity type configuration for the Bookshelf aggregate root.
/// Located in Application layer to keep data access logic close to the domain model.
/// </summary>
public class BookshelfEntityTypeConfiguration : IEntityTypeConfiguration<Core.BookshelfAggregate.Bookshelf>
{
    public void Configure(EntityTypeBuilder<Core.BookshelfAggregate.Bookshelf> builder)
    {
        builder.ToTable("Bookshelves");

        builder.HasKey(b => b.Id);

        builder.Property(b => b.Id)
            .HasConversion(id => id.Value, value => BookshelfId.From(value))
            .ValueGeneratedNever();

        builder.OwnsOne(b => b.Name, name =>
        {
            name.Property(n => n.Value)
                .HasColumnName("Name")
                .HasMaxLength(200)
                .IsRequired();
        });

        builder.Property(b => b.CreatedAt)
            .IsRequired();

        builder.HasMany(b => b.Books)
            .WithOne()
            .HasForeignKey(book => book.BookshelfId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
