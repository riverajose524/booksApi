using System.Net;
using System.Net.Http.Json;
using booksApi.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.MySql;

namespace booksApi.IntegrationTests;

public class BooksApiIntegrationTests : IAsyncLifetime
{
    private readonly MySqlContainer _mysql = new MySqlBuilder("mysql:8.4")
        .WithDatabase("booksapi_integration")
        .WithUsername("integrationuser")
        .WithPassword("integration-password")
        .Build();

    private WebApplicationFactory<Program> _factory = null!;
    private HttpClient _client = null!;

    public async Task InitializeAsync()
    {
        await _mysql.StartAsync();

        _factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.ConfigureAppConfiguration((_, configuration) =>
                {
                    configuration.AddInMemoryCollection(
                        new Dictionary<string, string?>
                        {
                            ["ConnectionStrings:BooksDatabase"] =
                                _mysql.GetConnectionString()
                        });
                });
            });

        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<BooksContext>();
        await context.Database.MigrateAsync();

        _client = _factory.CreateClient();
    }

    public async Task DisposeAsync()
    {
        _client.Dispose();
        _factory.Dispose();
        await _mysql.DisposeAsync();
    }

    [Fact]
    public async Task PostBook_ThenGetById_ReturnsSavedBook()
    {
        var request = new
        {
            title = "Integration Test Book",
            authorName = "Test Author",
            isAvailable = true
        };

        var postResponse = await _client.PostAsJsonAsync("/api/books", request);

        Assert.Equal(HttpStatusCode.Created, postResponse.StatusCode);

        var createdBook = await postResponse.Content.ReadFromJsonAsync<Book>();
        Assert.NotNull(createdBook);

        var getResponse = await _client.GetAsync($"/api/books/{createdBook.Id}");

        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        var savedBook = await getResponse.Content.ReadFromJsonAsync<Book>();
        Assert.NotNull(savedBook);
        Assert.Equal("Integration Test Book", savedBook.Title);
        Assert.Equal("Test Author", savedBook.AuthorName);
    }

    [Fact]
    public async Task PutBook_ThenGetById_ReturnsUpdatedBook()
    {
        var createResponse = await _client.PostAsJsonAsync("/api/books", new
        {
            title = "Original Title",
            authorName = "Original Author",
            isAvailable = true
        });

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var createdBook = await createResponse.Content.ReadFromJsonAsync<Book>();
        Assert.NotNull(createdBook);

        var updateResponse = await _client.PutAsJsonAsync(
            $"/api/books/{createdBook.Id}",
            new
            {
                title = "Updated Title",
                authorName = "Updated Author",
                isAvailable = false
            });

        Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);

        var getResponse = await _client.GetAsync($"/api/books/{createdBook.Id}");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        var savedBook = await getResponse.Content.ReadFromJsonAsync<Book>();
        Assert.NotNull(savedBook);
        Assert.Equal("Updated Title", savedBook.Title);
        Assert.Equal("Updated Author", savedBook.AuthorName);
        Assert.False(savedBook.IsAvailable);
    }

    [Fact]
    public async Task DeleteBook_ThenGetById_ReturnsNotFound()
    {
        var createResponse = await _client.PostAsJsonAsync("/api/books", new
        {
            title = "Book to Delete",
            authorName = "Test Author",
            isAvailable = true
        });

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var createdBook = await createResponse.Content.ReadFromJsonAsync<Book>();
        Assert.NotNull(createdBook);

        var deleteResponse = await _client.DeleteAsync(
            $"/api/books/{createdBook.Id}");

        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        var getResponse = await _client.GetAsync($"/api/books/{createdBook.Id}");
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }
}
