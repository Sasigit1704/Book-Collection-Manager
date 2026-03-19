using MongoDB.Driver;
using BookCollectionManagerApi.Models;
using BookCollectionManagerApi.Data;

namespace BookCollectionManagerApi.Services
{
    public class BookService : IBookService
    {
        private readonly IMongoCollection<Book> _books;

        public BookService(MongoDbContext context)
        {
            _books = context.Books;
        }

        public List<Book> GetAll() =>
            _books.Find(_ => true).ToList();

        public Book GetById(string id) =>
            _books.Find(b => b.Id == id).FirstOrDefault();

        public void Create(Book book)
        {
            var existing = _books.Find(b =>
            b.Title == book.Title &&
            b.Author == book.Author &&
            b.Year == book.Year
            ).FirstOrDefault();
            if (existing != null)
            {
                throw new Exception("Book already exists");
            }
            book.Id = null; // force MongoDB to generate ID
            _books.InsertOne(book);
        }

        public void Update(string id, Book book) {
            book.Id = id;
            _books.ReplaceOne(b => b.Id == id, book);
        }

        public void Delete(string id) =>
            _books.DeleteOne(b => b.Id == id);

        public void DeleteAll() =>
            _books.DeleteMany(_ => true);
    }
}