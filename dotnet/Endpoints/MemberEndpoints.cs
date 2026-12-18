using Library.Domain;
using Library.Services;

namespace Library.Endpoints;

public static class MemberEndpoints
{
    public static IEndpointRouteBuilder MapMembers(this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/api/members").WithTags("Members");

        g.MapGet("/", (IMemberStore s) => s.All());

        g.MapPost("/", (NewMember member, IMemberStore s) =>
        {
            var created = s.Add(member);
            return Results.Created($"/api/members/{created.Id}", created);
        });

        return app;
    }
}
