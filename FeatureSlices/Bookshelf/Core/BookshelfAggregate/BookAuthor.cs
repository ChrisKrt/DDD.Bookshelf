namespace Bookshelf.Core.BookshelfAggregate;

/// <summary>
/// Value object representing the author of a Book.
/// </summary>
public record BookAuthor
{
    public string Value { get; }

    private BookAuthor(string value) => Value = value;

    public static BookAuthor From(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Book author cannot be empty.", nameof(value));

        if (value.Length > 200)
            throw new ArgumentException("Book author cannot exceed 200 characters.", nameof(value));

        return new BookAuthor(value.Trim());
    }

    public override string ToString() => Value;
}
