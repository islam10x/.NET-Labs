using Library.Domain;

namespace Library.Services;

public interface IBookStore
{
    IReadOnlyList<Book> All();
    Book? Find(long id);
    Book Add(NewBook book);
    Book Save(Book book);
    bool Delete(long id);
}
