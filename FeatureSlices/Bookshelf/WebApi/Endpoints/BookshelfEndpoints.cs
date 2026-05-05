namespace Bookshelf.WebApi.Endpoints;

using Bookshelf.Application.Commands.AddBook;
using Bookshelf.Application.Commands.CreateBookshelf;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

/// <summary>
/// API endpoints for Bookshelf operations.
/// Follows the REPR pattern (Request/Endpoint/Response).
/// </summary>
public static class BookshelfEndpoints
{
    public static IEndpointRouteBuilder MapBookshelfEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/bookshelves")
            .WithTags("Bookshelves");

        group.MapPost("/", CreateBookshelf)
            .WithName("CreateBookshelf")
            .WithSummary("Create a new bookshelf");

        group.MapPost("/{bookshelfId:guid}/add-book", AddBook)
            .WithName("AddBook")
            .WithSummary("Add a book to an existing bookshelf (User Story 1.1.1)");

        return app;
    }

    private static async Task<IResult> CreateBookshelf(
        CreateBookshelfRequest request,
        CreateBookshelfHandler handler,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return Results.ValidationProblem(new Dictionary<string, string[]>
            {
                [nameof(request.Name)] = ["Bookshelf name is required."]
            });

        try
        {
            var response = await handler.HandleAsync(
                new CreateBookshelfCommand(request.Name),
                cancellationToken);

            return Results.Created($"/bookshelves/{response.Id}", response);
        }
        catch (ArgumentException ex)
        {
            return Results.ValidationProblem(new Dictionary<string, string[]>
            {
                ["name"] = [ex.Message]
            });
        }
    }

    private static async Task<IResult> AddBook(
        Guid bookshelfId,
        AddBookRequest request,
        AddBookHandler handler,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
            return Results.ValidationProblem(new Dictionary<string, string[]>
            {
                [nameof(request.Title)] = ["Book title is required."]
            });

        if (string.IsNullOrWhiteSpace(request.Author))
            return Results.ValidationProblem(new Dictionary<string, string[]>
            {
                [nameof(request.Author)] = ["Book author is required."]
            });

        try
        {
            var response = await handler.HandleAsync(
                new AddBookCommand(bookshelfId, request.Title, request.Author, request.Isbn),
                cancellationToken);

            return Results.Created(
                $"/bookshelves/{bookshelfId}/books/{response.BookId}",
                response);
        }
        catch (KeyNotFoundException ex)
        {
            return Results.NotFound(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return Results.ValidationProblem(new Dictionary<string, string[]>
            {
                ["request"] = [ex.Message]
            });
        }
        catch (InvalidOperationException ex)
        {
            return Results.Conflict(new { message = ex.Message });
        }
    }

    // Request models
    private record CreateBookshelfRequest(string Name);
    private record AddBookRequest(string Title, string Author, string? Isbn);
}
