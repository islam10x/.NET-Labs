using System.ComponentModel.DataAnnotations;

namespace Library.Domain;

public record Book(long Id, string Title, string Author, string Isbn, bool Available);

public record NewBook(
    [property: Required, MaxLength(200)] string Title,
    [property: Required] string Author,
    [property: Required, RegularExpression(@"^\d{13}$", ErrorMessage = "ISBN must be exactly 13 digits")] string Isbn);
