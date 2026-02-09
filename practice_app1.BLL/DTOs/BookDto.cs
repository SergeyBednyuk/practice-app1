namespace practice_app1.BLL.DTOs;

public record BookDto
{
    public Guid Id { get; init; }
    public required string Title { get; init; }
    public required string AuthorName { get; init; }
    public decimal Price { get; set; }
}