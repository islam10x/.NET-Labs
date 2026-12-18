using System.Collections.Concurrent;
using Library.Domain;

namespace Library.Services;

// singleton: one shared store for the whole app (like @ApplicationScoped in Lab 2)
public class InMemoryBookStore : IBookStore
{
    private readonly ConcurrentDictionary<long, Book> _books = new();
    private long _lastId;

    public IReadOnlyList<Book> All() => _books.Values.OrderBy(b => b.Id).ToList();

    public Book? Find(long id) => _books.GetValueOrDefault(id);

    public Book Add(NewBook book)
    {
        var id = Interlocked.Increment(ref _lastId);
        var created = new Book(id, book.Title, book.Author, book.Isbn, true);
        _books[id] = created;
        return created;
    }

    public Book Save(Book book)
    {
        _books[book.Id] = book;
        return book;
    }

    public bool Delete(long id) => _books.TryRemove(id, out _);
}
