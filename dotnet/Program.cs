using Library.Endpoints;
using Library.Services;

var builder = WebApplication.CreateBuilder(args);

// lifetimes: stores are shared by everyone (singleton), LoanService is per request (scoped)
builder.Services.AddSingleton<IBookStore, InMemoryBookStore>();
builder.Services.AddSingleton<IMemberStore, InMemoryMemberStore>();
builder.Services.AddSingleton<ILoanStore, InMemoryLoanStore>();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<LoanService>();

builder.Services.AddValidation();
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<LoanConflictHandler>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi(); // /openapi/v1.json
}

app.UseExceptionHandler();
app.UseStatusCodePages(); // empty 404s get a problem+json body too

// correlation id: reuse the caller's id or make a new one, send it back and log it
app.Use(async (ctx, next) =>
{
    var id = ctx.Request.Headers["X-Correlation-Id"].FirstOrDefault() ?? Guid.NewGuid().ToString();
    ctx.Items["CorrelationId"] = id;
    // set it when the response starts, so error responses (which clear headers) keep it too
    ctx.Response.OnStarting(() =>
    {
        ctx.Response.Headers["X-Correlation-Id"] = id;
        return Task.CompletedTask;
    });
    app.Logger.LogInformation("{Method} {Path} correlation-id={CorrelationId}", ctx.Request.Method, ctx.Request.Path, id);
    await next();
});

app.MapGet("/api/hello", (string? name) => new Greeting($"Hello, {name ?? "world"}"));
app.MapBooks();
app.MapMembers();
app.MapLoans();

app.Run();

public record Greeting(string Message);

// lets WebApplicationFactory<Program> in the test project see the entry point
public partial class Program { }
