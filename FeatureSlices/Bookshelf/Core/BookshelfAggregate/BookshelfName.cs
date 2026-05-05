namespace Bookshelf.Core.BookshelfAggregate;

/// <summary>
/// Value object representing the name of a Bookshelf.
/// </summary>
public record BookshelfName
{
    public string Value { get; }

    private BookshelfName(string value) => Value = value;

    public static BookshelfName From(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Bookshelf name cannot be empty.", nameof(value));

        if (value.Length > 200)
            throw new ArgumentException("Bookshelf name cannot exceed 200 characters.", nameof(value));

        return new BookshelfName(value.Trim());
    }

    public override string ToString() => Value;
}
