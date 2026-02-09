using practice_app1.BLL.DTOs;

namespace practice_app1.BLL.ServicesInterfases;

public interface IBookService
{
    Task<ApiResponse<IEnumerable<BookDto>>> GetAllBooksAsync(CancellationToken token);
    Task<ApiResponse<BookDto>> GetBookByIdAsync(Guid bookId, CancellationToken token);
    Task<ApiResponse<BookDto>> GetBookByAuthorId(Guid authorId, CancellationToken token);
    Task<ApiResponse<BookDto>> CreateBookAsync(CreateBookDto createBook, CancellationToken token);
    Task<ApiResponse<BookDto>> UpdateBookAsync(UpdateBookDto updateBook, CancellationToken token);
    Task<ApiResponse<BookDto>> DeleteBookAsync(Guid id, CancellationToken token);
}