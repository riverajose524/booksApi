using booksApi.Models;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{

    private readonly IBooks _book;


    public BooksController(IBooks book)
    {
        _book = book;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Book>>> GetAllBooks()
    {
        var books = await _book.GetAllBooksAsync();
        return Ok(books);
    }
    [HttpGet("{id}")]
    public async Task<ActionResult<Book>> GetBookById(long id)
    {
        var book = await _book.GetBookByIdAsync(id);

        if (book is null)
        {
            return NotFound();
        }

        return Ok(book);
    }

    [HttpPost]
    public async Task<ActionResult<Book>> AddBook(Book book)
    {
        var addedBook = await _book.AddBookAsync(book);

        return CreatedAtAction(
            nameof(GetBookById),
            new { id = addedBook.Id },
            addedBook);
    }

}