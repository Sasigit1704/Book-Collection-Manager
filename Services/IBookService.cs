using BookCollectionManagerApi.Models;

namespace BookCollectionManagerApi.Services
{
    public interface IBookService
    {
        List<Book> GetAll();

        Book? GetById(string id);

        void Create(Book book);

        void Update(string id, Book book);

        void Delete(string id);

        void DeleteAll();
    }
}