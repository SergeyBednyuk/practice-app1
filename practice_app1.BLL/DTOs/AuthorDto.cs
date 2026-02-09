namespace practice_app1.BLL.DTOs;

public record AuthorDto
{
    public Guid Id { get; init; }
    public required string Name { get; init; }
}