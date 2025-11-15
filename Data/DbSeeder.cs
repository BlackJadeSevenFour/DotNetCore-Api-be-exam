using MongoDB.Driver;
using SpringExam.Models;

namespace SpringExam.Data
{
    /// <summary>
    /// Database seeder for initial data - DEPRECATED: Use MongoDbSeeder instead
    /// </summary>
    [Obsolete("Use MongoDbSeeder instead")]
    public static class DbSeeder
    {
        public static async Task SeedAsync(MongoDbContext context)
        {
            // This seeder is deprecated. Use MongoDbSeeder instead.
            await Task.CompletedTask;
        }
    }
}
