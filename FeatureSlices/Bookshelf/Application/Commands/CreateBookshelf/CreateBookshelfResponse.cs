namespace Bookshelf.Application.Commands.CreateBookshelf;

/// <summary>
/// Response returned after successfully creating a Bookshelf.
/// </summary>
/// <param name="Id">The unique identifier of the created bookshelf.</param>
/// <param name="Name">The name of the created bookshelf.</param>
/// <param name="CreatedAt">Timestamp when the bookshelf was created.</param>
public record CreateBookshelfResponse(Guid Id, string Name, DateTimeOffset CreatedAt);
