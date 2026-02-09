namespace practice_app1.BLL.DTOs;

public record UpdateBookDto(Guid bookId, string Title, Guid authorId, decimal Price, int StockQuantity);