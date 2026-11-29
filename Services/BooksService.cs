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

    public async Task<Book?> UpdateBookAsync(long id, Book updatedBook)
    {
        var book = await _context.Books.FindAsync(id);

        if (book is null)
        {
            return null;
        }

        book.Title = updatedBook.Title;
        book.AuthorName = updatedBook.AuthorName;
        book.IsAvailable = updatedBook.IsAvailable;

        await _context.SaveChangesAsync();
        return book;
    }

    public async Task<bool> DeleteBookAsync(long id)
    {
        var book = await _context.Books.FindAsync(id);

        if (book is null)
        {
            return false;
        }

        _context.Books.Remove(book);
        await _context.SaveChangesAsync();
        return true;
    }
}