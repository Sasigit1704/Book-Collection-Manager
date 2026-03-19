using MongoDB.Driver;
using BookCollectionManagerApi.Models;

namespace BookCollectionManagerApi.Data

{
    public class MongoDbContext
    {
        private readonly IMongoDatabase _database;

        public MongoDbContext(IConfiguration config)
        {
            var client = new MongoClient(config["MongoDB:ConnectionString"]);
            _database = client.GetDatabase(config["MongoDB:Database"]);
        }

        public IMongoCollection<Book> Books =>
            _database.GetCollection<Book>("Books");
    }
}