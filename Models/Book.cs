using System.ComponentModel.DataAnnotations;

namespace booksApi.Models;

public class Book
{
    public long Id { get; set; }
    [Required]
    public string Title { get; set; } = "";
    [Required]
    public string AuthorName { get; set; } = "";
    public bool IsAvailable { get; set; }
}