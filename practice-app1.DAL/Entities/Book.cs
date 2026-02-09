namespace practice_app1.DAL.Entities;

public class Book
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Author { get; set; }
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
}