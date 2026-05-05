namespace Bookshelf.Core.BookshelfAggregate;

/// <summary>
/// Value object representing the title of a Book.
/// </summary>
public record BookTitle
{
    public string Value { get; }

    private BookTitle(string value) => Value = value;

    public static BookTitle From(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Book title cannot be empty.", nameof(value));

        if (value.Length > 500)
            throw new ArgumentException("Book title cannot exceed 500 characters.", nameof(value));

        return new BookTitle(value.Trim());
    }

    public override string ToString() => Value;
}
