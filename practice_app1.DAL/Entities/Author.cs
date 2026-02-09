using System.ComponentModel.DataAnnotations;

namespace DAL.Entities;

public class Author
{
    [Key]
    public Guid Id { get; set; }
    public required string Name { get; set; }
    
    public ICollection<Book> Books { get; set; } = new List<Book>();
}