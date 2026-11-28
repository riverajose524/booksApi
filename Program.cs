using Microsoft.EntityFrameworkCore;
using booksApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddScoped<IBooks, BooksService>();

var connectionString = builder.Configuration
    .GetConnectionString("BooksDatabase")
    ?? throw new InvalidOperationException(
        "Connection string 'BooksDatabase' was not found.");

builder.Services.AddDbContext<BooksContext>(options =>
    options.UseMySQL(connectionString));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUi(options =>
    {
        options.DocumentPath = "/openapi/v1.json";
    });
}



app.UseHttpsRedirection();
app.UseDefaultFiles();
app.UseStaticFiles();
app.UseAuthorization();
app.MapControllers();

app.Run();