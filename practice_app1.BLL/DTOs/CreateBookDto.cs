namespace practice_app1.BLL.DTOs;

public record CreateBookDto(string Title, Guid authorId, decimal Price, int StockQuantity);