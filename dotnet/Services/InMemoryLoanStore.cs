using System.Collections.Concurrent;
using Library.Domain;

namespace Library.Services;

public class InMemoryLoanStore : ILoanStore
{
    private readonly ConcurrentDictionary<long, Loan> _loans = new();
    private long _lastId;

    public Loan? Find(long id) => _loans.GetValueOrDefault(id);

    public IReadOnlyList<Loan> ActiveForMember(long memberId) =>
        _loans.Values.Where(l => l.MemberId == memberId && l.Active).ToList();

    public Loan Add(long bookId, long memberId, DateTime loanedAt)
    {
        var id = Interlocked.Increment(ref _lastId);
        var loan = new Loan(id, bookId, memberId, loanedAt, null);
        _loans[id] = loan;
        return loan;
    }

    public Loan Save(Loan loan)
    {
        _loans[loan.Id] = loan;
        return loan;
    }
}
