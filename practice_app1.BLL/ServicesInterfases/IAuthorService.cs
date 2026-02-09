using practice_app1.BLL.DTOs;

namespace practice_app1.BLL.ServicesInterfases;

public interface IAuthorService
{
    Task<ApiResponse<IEnumerable<AuthorDto>>> GetAllAuthorsAsync(CancellationToken token);
    Task<ApiResponse<AuthorDto>> GetAuthorByIdAsync(Guid authorId, CancellationToken token);
    Task<ApiResponse<AuthorDto>> CreateAuthorAsync(CreateAuthorDto createAuthor);
    Task<ApiResponse<AuthorDto>> UpdateAuthorAsync(UpdateAuthorDto updateAuthor);
    Task<ApiResponse<AuthorDto>> DeleteAuthorAsync(Guid authorId);
}