namespace Bookshelf.Application.Commands.CreateBookshelf;

/// <summary>
/// Command to create a new Bookshelf.
/// </summary>
/// <param name="Name">The name for the new bookshelf.</param>
public record CreateBookshelfCommand(string Name);
