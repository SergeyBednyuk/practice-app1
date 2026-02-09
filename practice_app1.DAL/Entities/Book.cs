using System.ComponentModel.DataAnnotations;

namespace DAL.Entities;

public class Book
{
    [Key]
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    
    public Guid AuthorId { get; set; }
    public Author? Author { get; set; }
}