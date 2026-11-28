using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using booksApi.Models;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace booksApi.Tests;

public class UnitTest1
{
    [Fact]
    public async Task GetAllBooks_ReturnsOkWithBooks()
    {
        var expectedBooks = new List<Book>
        {
            new() { Id = 1, Title = "Dune", AuthorName = "Frank Herbert" }
        };
        var controller = new global::BooksController(new FakeBooks(expectedBooks));

        var result = await controller.GetAllBooks();

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var actualBooks = Assert.IsAssignableFrom<IEnumerable<Book>>(okResult.Value);
        Assert.Equal(expectedBooks, actualBooks);
    }

    [Fact]
    public async Task GetBookById_WhenFound_ReturnsOkWithBook()
    {
        var expectedBook = new Book
        {
            Id = 1,
            Title = "Dune",
            AuthorName = "Frank Herbert"
        };
        var controller = new global::BooksController(
            new FakeBooks(new List<Book> { expectedBook }));

        var result = await controller.GetBookById(expectedBook.Id);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(expectedBook, okResult.Value);
    }

    [Fact]
    public async Task GetBookById_WhenMissing_ReturnsNotFound()
    {
        var controller = new global::BooksController(
            new FakeBooks(new List<Book>()));

        var result = await controller.GetBookById(999);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task AddBook_ReturnsCreatedWithAddedBook()
    {
        var controller = new global::BooksController(
            new FakeBooks(new List<Book>()));
        var book = new Book
        {
            Title = "Dune",
            AuthorName = "Frank Herbert"
        };

        var result = await controller.AddBook(book);

        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(global::BooksController.GetBookById), createdResult.ActionName);
        Assert.Equal(book.Id, createdResult.RouteValues!["id"]);
        Assert.Same(book, createdResult.Value);
    }

    private sealed class FakeBooks : global::IBooks
    {
        private readonly List<Book> _books;

        public FakeBooks(List<Book> books)
        {
            _books = books;
        }

        public Task<List<Book>> GetAllBooksAsync()
        {
            return Task.FromResult(_books);
        }

        public Task<Book?> GetBookByIdAsync(long id)
        {
            return Task.FromResult(_books.FirstOrDefault(book => book.Id == id));
        }

        public Task<Book> AddBookAsync(Book book)
        {
            if (book.Id == 0)
            {
                book.Id = _books.Count == 0 ? 1 : _books.Max(item => item.Id) + 1;
            }

            _books.Add(book);
            return Task.FromResult(book);
        }
    }
}