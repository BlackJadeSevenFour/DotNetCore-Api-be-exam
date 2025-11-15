using MongoDB.Driver;
using MongoDB.Bson;
using SpringExam.Models;

namespace SpringExam.Data
{
    /// <summary>
    /// MongoDB context for database operations
    /// </summary>
    public class MongoDbContext
    {
        private readonly IMongoDatabase _database;

        public MongoDbContext(IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("MongoDB") ?? "mongodb://localhost:27017";
            var databaseName = configuration.GetValue<string>("MongoDB:DatabaseName") ?? "spring_db";
            
            var client = new MongoClient(connectionString);
            _database = client.GetDatabase(databaseName);
        }

        /// <summary>
        /// Exams collection
        /// </summary>
        public IMongoCollection<Exam> Exams => _database.GetCollection<Exam>("exams");

        /// <summary>
        /// Drop all collections (for testing/reset purposes)
        /// </summary>
        public void DropAllCollections()
        {
            _database.DropCollection("exams");
        }

        /// <summary>
        /// Create indexes for better performance
        /// </summary>
        public async Task CreateIndexesAsync()
        {       
            // Create exams collection and indexes
            var examIndexKeysDefinition = Builders<Exam>.IndexKeys
                .Ascending(e => e.Number);

            var examIndexModel = new CreateIndexModel<Exam>(examIndexKeysDefinition);
            await Exams.Indexes.CreateOneAsync(examIndexModel);
        }

        /// <summary>
        /// Create collections if they don't exist
        /// </summary>
        public async Task CreateCollectionsIfNotExistAsync()
        {
            var collections = await _database.ListCollectionNamesAsync();
            var collectionList = await collections.ToListAsync();

            // Create exams collection if not exists
            if (!collectionList.Contains("exams"))
            {
                await _database.CreateCollectionAsync("exams");
            }
        }
    }
}
