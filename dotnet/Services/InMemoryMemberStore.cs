using System.Collections.Concurrent;
using Library.Domain;

namespace Library.Services;

public class InMemoryMemberStore : IMemberStore
{
    private readonly ConcurrentDictionary<long, Member> _members = new();
    private long _lastId;

    public IReadOnlyList<Member> All() => _members.Values.OrderBy(m => m.Id).ToList();

    public Member? Find(long id) => _members.GetValueOrDefault(id);

    public Member Add(NewMember member)
    {
        var id = Interlocked.Increment(ref _lastId);
        var created = new Member(id, member.Name, member.Email);
        _members[id] = created;
        return created;
    }
}
