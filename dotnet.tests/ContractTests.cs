using System.Net;
using System.Net.Http.Json;
using Library.Domain;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Library.Tests;

// the same 8 scenarios as the Lab 2 JUnit suite, but the app runs in memory (no server, no container)
public class ContractTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client = factory.CreateClient();

    private async Task<Book> CreateBook(string title = "The Botany of Desire")
    {
        var res = await _client.PostAsJsonAsync("/api/books", new { title, author = "Michael Pollan", isbn = "9780375760396" });
        res.EnsureSuccessStatusCode();
        return (await res.Content.ReadFromJsonAsync<Book>())!;
    }

    private async Task<Member> CreateMember()
    {
        var res = await _client.PostAsJsonAsync("/api/members", new { name = "Ada Lovelace", email = "ada@campus.edu" });
        res.EnsureSuccessStatusCode();
        return (await res.Content.ReadFromJsonAsync<Member>())!;
    }

    private Task<HttpResponseMessage> Borrow(long bookId, long memberId) =>
        _client.PostAsJsonAsync("/api/loans", new { bookId, memberId });

    [Fact]
    public async Task Create_valid_book_returns_201_with_location()
    {
        var res = await _client.PostAsJsonAsync("/api/books",
            new { title = "The Botany of Desire", author = "Michael Pollan", isbn = "9780375760396" });

        Assert.Equal(HttpStatusCode.Created, res.StatusCode);
        var book = await res.Content.ReadFromJsonAsync<Book>();
        Assert.Equal($"/api/books/{book!.Id}", res.Headers.Location?.ToString());
        Assert.True(book.Available);
    }

    [Fact]
    public async Task Blank_title_returns_400_problem_details()
    {
        var res = await _client.PostAsJsonAsync("/api/books", new { title = "", author = "x", isbn = "9780375760396" });

        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
        Assert.Equal("application/problem+json", res.Content.Headers.ContentType?.MediaType);
        var body = await res.Content.ReadAsStringAsync();
        Assert.Contains("\"errors\"", body);
        Assert.Contains("Title", body);
    }

    [Fact]
    public async Task Unknown_id_returns_404_problem_details()
    {
        var res = await _client.GetAsync("/api/books/999999");

        Assert.Equal(HttpStatusCode.NotFound, res.StatusCode);
        Assert.Equal("application/problem+json", res.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Delete_returns_204_and_book_is_gone()
    {
        var book = await CreateBook();

        var res = await _client.DeleteAsync($"/api/books/{book.Id}");

        Assert.Equal(HttpStatusCode.NoContent, res.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync($"/api/books/{book.Id}")).StatusCode);
    }

    [Fact]
    public async Task Borrow_available_book_returns_201()
    {
        var book = await CreateBook();
        var member = await CreateMember();

        var res = await Borrow(book.Id, member.Id);

        Assert.Equal(HttpStatusCode.Created, res.StatusCode);
        var loan = await res.Content.ReadFromJsonAsync<Loan>();
        Assert.Equal(book.Id, loan!.BookId);
        Assert.Null(loan.ReturnedAt);
    }

    [Fact]
    public async Task Borrow_same_book_twice_returns_409()
    {
        var book = await CreateBook();
        var member = await CreateMember();
        await Borrow(book.Id, member.Id);

        var res = await Borrow(book.Id, member.Id);

        Assert.Equal(HttpStatusCode.Conflict, res.StatusCode);
        Assert.Equal("application/problem+json", res.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Fourth_loan_for_a_member_returns_409()
    {
        var member = await CreateMember();
        for (var i = 0; i < 3; i++)
        {
            var book = await CreateBook($"Book {i}");
            Assert.Equal(HttpStatusCode.Created, (await Borrow(book.Id, member.Id)).StatusCode);
        }
        var fourth = await CreateBook("Book 4");

        var res = await Borrow(fourth.Id, member.Id);

        Assert.Equal(HttpStatusCode.Conflict, res.StatusCode);
    }

    [Fact]
    public async Task Return_loan_returns_200_and_book_is_available_again()
    {
        var book = await CreateBook();
        var member = await CreateMember();
        var loan = await (await Borrow(book.Id, member.Id)).Content.ReadFromJsonAsync<Loan>();

        var res = await _client.PostAsync($"/api/loans/{loan!.Id}/return", null);

        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        var returned = await res.Content.ReadFromJsonAsync<Loan>();
        Assert.NotNull(returned!.ReturnedAt);
        var again = await _client.GetFromJsonAsync<Book>($"/api/books/{book.Id}");
        Assert.True(again!.Available);
    }
}
