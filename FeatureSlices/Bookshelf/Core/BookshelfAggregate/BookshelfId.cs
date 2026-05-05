namespace Bookshelf.Core.BookshelfAggregate;

/// <summary>
/// Value object representing the unique identity of a Bookshelf aggregate.
/// </summary>
public record BookshelfId(Guid Value)
{
    public static BookshelfId New() => new(Guid.NewGuid());

    public static BookshelfId From(Guid value)
    {
        if (value == Guid.Empty)
            throw new ArgumentException("BookshelfId cannot be empty.", nameof(value));

        return new BookshelfId(value);
    }

    public override string ToString() => Value.ToString();
}
