using booksApi.Models;

public interface IBooks
{

    Task<List<Book>> GetAllBooksAsync();
    Task<Book?> GetBookByIdAsync(long id);
    Task<Book> AddBookAsync(Book book);
    Task<Book?> UpdateBookAsync(long id, Book book);
    Task<bool> DeleteBookAsync(long id);

}