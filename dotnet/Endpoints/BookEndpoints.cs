using Library.Domain;
using Library.Services;

namespace Library.Endpoints;

public static class BookEndpoints
{
    public static IEndpointRouteBuilder MapBooks(this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/api/books").WithTags("Books");

        g.MapGet("/", (IBookStore s) => s.All());

        g.MapGet("/{id:long}", (long id, IBookStore s) =>
            s.Find(id) is { } b ? Results.Ok(b) : Results.NotFound());

        g.MapPost("/", (NewBook book, IBookStore s) =>
        {
            var created = s.Add(book);
            return Results.Created($"/api/books/{created.Id}", created);
        });

        g.MapPut("/{id:long}", (long id, NewBook book, IBookStore s) =>
        {
            if (s.Find(id) is not { } existing) return Results.NotFound();
            var updated = s.Save(existing with { Title = book.Title, Author = book.Author, Isbn = book.Isbn });
            return Results.Ok(updated);
        });

        g.MapDelete("/{id:long}", (long id, IBookStore s) =>
            s.Delete(id) ? Results.NoContent() : Results.NotFound());

        return app;
    }
}
