using BookCollectionManagerApi.Data;
using BookCollectionManagerApi.Services;

var builder = WebApplication.CreateBuilder(args);
// Controllers
builder.Services.AddControllers();

// Add services
builder.Services.AddOpenApi();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Dependency Injection
builder.Services.AddSingleton<MongoDbContext>();
builder.Services.AddScoped<IBookService, BookService>();

var app = builder.Build();

// Configure middleware (AFTER app creation)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.MapOpenApi();
    app.MapControllers();
}

app.UseHttpsRedirection();

app.Run();