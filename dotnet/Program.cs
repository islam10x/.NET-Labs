using Library.Endpoints;
using Library.Services;

var builder = WebApplication.CreateBuilder(args);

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
    app.MapOpenApi();
}

app.UseExceptionHandler();
app.UseStatusCodePages();

// correlation id
app.Use(async (ctx, next) =>
{
    var id = ctx.Request.Headers["X-Correlation-Id"].FirstOrDefault() ?? Guid.NewGuid().ToString();
    ctx.Items["CorrelationId"] = id;
    // added on start, otherwise the error responses lose it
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

// needed for the tests
public partial class Program { }
