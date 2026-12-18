using Library.Domain;

namespace Library.Services;

// scoped: a new one per request, it only holds references to the singleton stores
public class LoanService(IBookStore books, IMemberStore members, ILoanStore loans, TimeProvider clock)
{
    public const int MaxActiveLoans = 3;

    // all requests share the same stores, so two borrows of the same book
    // at the same moment could both pass the "available" check -> lock it
    private static readonly Lock BorrowLock = new();

    public Loan Borrow(long bookId, long memberId)
    {
        lock (BorrowLock)
        {
            var book = books.Find(bookId) ?? throw new NotFoundException($"Book {bookId} not found");
            if (members.Find(memberId) is null)
                throw new NotFoundException($"Member {memberId} not found");

            if (!book.Available)
                throw new LoanConflictException($"Book {bookId} is already on loan");
            if (loans.ActiveForMember(memberId).Count >= MaxActiveLoans)
                throw new LoanConflictException($"Member {memberId} already has {MaxActiveLoans} active loans");

            books.Save(book with { Available = false });
            return loans.Add(bookId, memberId, clock.GetUtcNow().UtcDateTime);
        }
    }

    public Loan GiveBack(long loanId)
    {
        lock (BorrowLock)
        {
            var loan = loans.Find(loanId) ?? throw new NotFoundException($"Loan {loanId} not found");
            if (!loan.Active)
                throw new LoanConflictException($"Loan {loanId} was already returned");

            if (books.Find(loan.BookId) is { } book)
                books.Save(book with { Available = true });

            return loans.Save(loan with { ReturnedAt = clock.GetUtcNow().UtcDateTime });
        }
    }
}
