using Library.Domain;
using Library.Services;

namespace Library.Endpoints;

public static class LoanEndpoints
{
    public static IEndpointRouteBuilder MapLoans(this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/api/loans").WithTags("Loans");

        // 404 / 409 are thrown by LoanService and turned into problem+json by the handlers
        g.MapPost("/", (NewLoan request, LoanService loans) =>
        {
            var loan = loans.Borrow(request.BookId, request.MemberId);
            return Results.Created($"/api/loans/{loan.Id}", loan);
        });

        g.MapPost("/{id:long}/return", (long id, LoanService loans) => Results.Ok(loans.GiveBack(id)));

        return app;
    }
}
