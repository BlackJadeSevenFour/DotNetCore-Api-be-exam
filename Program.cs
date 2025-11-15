using SpringExam.Data;
using SpringExam.Repositories;
using SpringExam.Repositories.Interfaces;
using SpringExam.Services;
using SpringExam.Services.Interfaces;
using SpringExam.Middleware;
using SpringExam.Validators;
using SpringExam.Dtos;
using SpringExam.Models;
using FluentValidation.AspNetCore;
using FluentValidation;
using System.Reflection;
using MongoDB.Bson.Serialization;

// Configure MongoDB to ignore extra elements during deserialization
BsonClassMap.RegisterClassMap<Exam>(cm =>
{
    cm.AutoMap();
    cm.SetIgnoreExtraElements(true);
});

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Restful API with MongoDB", Version = "v1" });
    
    // Include XML Comments
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        c.IncludeXmlComments(xmlPath);
    }
});

// MongoDB Context
builder.Services.AddSingleton<MongoDbContext>();

// Repository pattern
builder.Services.AddScoped<IExamRepository, MongoExamRepository>();

// Services
builder.Services.AddScoped<IExamService, MongoExamService>();

// AutoMapper
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

// FluentValidation
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddFluentValidationClientsideAdapters();
builder.Services.AddScoped<IValidator<CreateExamDto>, CreateExamDtoValidator>();
builder.Services.AddScoped<IValidator<UpdateExamDto>, UpdateExamDtoValidator>();

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Restful API with MongoDB V1");
        c.RoutePrefix = string.Empty; // Set Swagger UI at apps root
    });
}

// Custom middleware
app.UseMiddleware<RequestLoggingMiddleware>();
app.UseMiddleware<GlobalExceptionHandlingMiddleware>();

// Skip HTTPS redirection in development
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseCors("AllowAll");

app.UseAuthorization();

app.MapControllers();

// Seed MongoDB data
using (var scope = app.Services.CreateScope())
{
    try
    {
        var mongoContext = scope.ServiceProvider.GetRequiredService<MongoDbContext>();
        await MongoDbSeeder.SeedAsync(mongoContext);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Warning: Could not connect to MongoDB. API will run without database seeding. Error: {ex.Message}");
    }
}

app.Run();
