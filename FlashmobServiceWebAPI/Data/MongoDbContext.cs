using MongoDB.Driver;
using FlashmobServiceWebAPI.Models;

namespace FlashmobServiceWebAPI.Data
{
    public class MongoDbContext
    {
        private readonly IMongoDatabase _database;

        public MongoDbContext(IMongoClient client, IConfiguration configuration)
        {
            var databaseName = configuration.GetConnectionString("MongoDatabase") ?? "Flashmob";
            _database = client.GetDatabase(databaseName);
        }

        public IMongoCollection<User> Users => _database.GetCollection<User>("Users");
    }
}