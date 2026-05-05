namespace Bookshelf.Core.BookshelfAggregate;

/// <summary>
/// Value object representing the ISBN of a Book (optional).
/// Supports ISBN-10 and ISBN-13 formats.
/// </summary>
public record BookIsbn
{
    public string Value { get; }

    private BookIsbn(string value) => Value = value;

    public static BookIsbn From(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("ISBN cannot be empty.", nameof(value));

        var normalized = value.Replace("-", "").Replace(" ", "");

        if (normalized.Length != 10 && normalized.Length != 13)
            throw new ArgumentException("ISBN must be 10 or 13 digits (hyphens ignored).", nameof(value));

        if (!normalized.All(c => char.IsDigit(c) || (c == 'X' && normalized.Length == 10 && normalized.EndsWith("X"))))
            throw new ArgumentException("ISBN contains invalid characters.", nameof(value));

        return new BookIsbn(normalized);
    }

    public override string ToString() => Value;
}
