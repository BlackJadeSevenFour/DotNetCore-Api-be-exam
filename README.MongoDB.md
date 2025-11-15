# MongoDB Integration for SpringExam

This document explains how to use the MongoDB integration with your existing SpringExam API project.

## Setup Instructions

### 1. Install MongoDB
Make sure you have MongoDB installed and running locally:
- Download and install MongoDB Community Server from https://www.mongodb.com/try/download/community
- Start MongoDB service (it runs on port 27017 by default)

### 2. Update Dependencies
The project has been updated with MongoDB NuGet packages:
- `MongoDB.Driver` (v2.25.0)
- `MongoDB.Bson` (v2.25.0)

### 3. Configuration
MongoDB connection settings are configured in:
- `appsettings.json` - Production settings
- `appsettings.Development.json` - Development settings

```json
{
  "ConnectionStrings": {
    "MongoDB": "mongodb://localhost:27017"
  },
  "MongoDB": {
    "DatabaseName": "SpringExamDb"
  }
}
```

### 4. Switch to MongoDB
To use MongoDB instead of the in-memory database:

#### Option A: Replace Program.cs (Recommended)
1. Backup your current `Program.cs`
2. Rename `Program.Mongo.cs` to `Program.cs`
3. Update the service registration as shown in the new file

#### Option B: Manual Integration
Add these services to your existing `Program.cs`:

```csharp
// MongoDB Context
builder.Services.AddSingleton<MongoDbContext>();

// Repository pattern
builder.Services.AddScoped<IProductRepository, MongoProductRepository>();

// Seed MongoDB data
using (var scope = app.Services.CreateScope())
{
    var mongoContext = scope.ServiceProvider.GetRequiredService<MongoDbContext>();
    await MongoDbSeeder.SeedAsync(mongoContext);
}
```

## Features

### MongoDB Context (`MongoDbContext`)
- Connection management
- Collection access
- Index creation
- Database utilities

## Data Model

The `Product` model remains the same but is stored as a BSON document in MongoDB:

```csharp
public class Product
{
    public int Id { get; set; }                    // Auto-generated sequential ID
    public string Name { get; set; }               // Product name (max 100 chars)
    public string? Description { get; set; }       // Description (max 500 chars)
    public decimal Price { get; set; }             // Price (0.01 - 10000.00)
    public int Quantity { get; set; }              // Stock quantity (>= 0)
    public string? Category { get; set; }          // Category (max 50 chars)
    public DateTime CreatedAt { get; set; }        // Creation timestamp
    public DateTime UpdatedAt { get; set; }        // Last update timestamp
    public bool IsActive { get; set; }             // Active status
}
```

## Sample Data

The seeder creates realistic mock data including:

### Electronics
- Laptop Pro (13-inch, 15-inch)
- Wireless Mouse, USB-C Hub
- Mechanical Keyboard, 4K Monitor
- Smartphone, Tablet, Bluetooth Headphones

### Clothing
- Cotton T-Shirt (S, M, L)
- Denim Jeans, Winter Jacket

### Sports & Recreation
- Running Shoes (Size 9, 10)
- Yoga Mat, Dumbbells Set

### Books
- Programming Books (Beginner, Advanced)
- Fiction Novels, Cookbooks

### Home & Garden
- Coffee Maker, Desk Lamp, Plant Pot

### And more categories:
- Toys, Food, Beauty, Automotive, Health

## Performance Features

### Indexes
Automatic index creation on:
- Product name (ascending)
- Category (ascending)
- Description (text index)

### Search Capabilities
- Case-insensitive search
- Search across name, description, and category
- Full-text search with regex support

## Development Tips

### MongoDB Compass
Use MongoDB Compass to visualize your data:
1. Install MongoDB Compass
2. Connect to `mongodb://localhost:27017`
3. Browse the `SpringExamDb` database
4. View the `exams` collection

### Resetting Data
To clear and reseed the database:

```csharp
using (var scope = app.Services.CreateScope())
{
    var mongoContext = scope.ServiceProvider.GetRequiredService<MongoDbContext>();
    mongoContext.DropAllCollections();
    await MongoDbSeeder.SeedAsync(mongoContext);
}
```

### Connection Strings
For different environments:

**Local MongoDB:**
```
mongodb://localhost:27017
```

**MongoDB Atlas (Cloud):**
```
mongodb+srv://username:password@cluster.mongodb.net/SpringExamDb?retryWrites=true&w=majority
```

**Docker MongoDB:**
```
mongodb://admin:password@localhost:27017/SpringExamDb?authSource=admin
```

## Troubleshooting

### Common Issues

1. **MongoDB not running**
   - Ensure MongoDB service is started
   - Check if port 27017 is available

2. **Connection refused**
   - Verify connection string in appsettings.json
   - Check MongoDB is accepting connections

3. **Authentication issues**
   - Update connection string with credentials
   - Ensure user has database permissions

### Debugging
Enable MongoDB logging in `appsettings.Development.json`:

```json
{
  "Logging": {
    "MongoDB.Driver": "Debug"
  }
}
```

## Migration from Entity Framework

To migrate from EF Core InMemory to MongoDB:

1. **Keep existing DTOs and validators** - No changes needed
2. **Replace repository implementation** - Use `MongoProductRepository`
3. **Update service registration** - Register MongoDB services
4. **Update seeding logic** - Use `MongoDbSeeder`
5. **Test all endpoints** - Functionality should remain identical

The beauty of this architecture is that the controllers, DTOs, and business logic remain unchanged - only the data access layer is replaced.
