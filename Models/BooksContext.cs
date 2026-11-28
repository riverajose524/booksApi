using Microsoft.EntityFrameworkCore;

namespace booksApi.Models;

public class BooksContext : DbContext
{
    public BooksContext(DbContextOptions<BooksContext> options)
        : base(options)
    {
    }

    public DbSet<Book> Books { get; set; } = null!;
}