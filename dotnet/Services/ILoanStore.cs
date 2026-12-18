using Library.Domain;

namespace Library.Services;

public interface ILoanStore
{
    Loan? Find(long id);
    IReadOnlyList<Loan> ActiveForMember(long memberId);
    Loan Add(long bookId, long memberId, DateTime loanedAt);
    Loan Save(Loan loan);
}
