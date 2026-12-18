using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Library.Domain;

public record Loan(long Id, long BookId, long MemberId, DateTime LoanedAt, DateTime? ReturnedAt)
{
    [JsonIgnore]
    public bool Active => ReturnedAt is null;
}

public record NewLoan(
    [property: Range(1, long.MaxValue, ErrorMessage = "bookId must be a positive id")] long BookId,
    [property: Range(1, long.MaxValue, ErrorMessage = "memberId must be a positive id")] long MemberId);
