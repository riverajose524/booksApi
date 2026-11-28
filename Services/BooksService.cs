using booksApi.Models;
using Microsoft.EntityFrameworkCore;


public class BooksService : IBooks
{

    private readonly BooksContext _context;

    public BooksService(BooksContext context)
    {
        _context = context;
    }
    public async Task<List<Book>> GetAllBooksAsync()
    {
        return await _context.Books.ToListAsync();
    }
    public async Task<Book?> GetBookByIdAsync(long id)
    {
        return await _context.Books.FindAsync(id);
    }
    public async Task<Book> AddBookAsync(Book book)
    {
        _context.Books.Add(book);
        await _context.SaveChangesAsync();
        return book;
    }
}