using AutoMapper;
using DAL.Entities;
using DAL.Interfaces;
using FluentValidation;
using Microsoft.Extensions.Logging;
using practice_app1.BLL.DTOs;
using practice_app1.BLL.ServicesInterfases;

namespace practice_app1.BLL.Services;

public class AuthorService(
    IMapper mapper,
    ILogger<AuthorService> logger,
    IUnitOfWork unitOfWork,
    IValidator<CreateAuthorDto> createAuthorValidator,
    IValidator<UpdateAuthorDto> updateAuthorValidator) : IAuthorService
{
    private readonly IMapper _mapper = mapper;
    private readonly ILogger<AuthorService> _logger = logger;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    private readonly IValidator<CreateAuthorDto> _createAuthorValidator = createAuthorValidator;
    private readonly IValidator<UpdateAuthorDto> _updateAuthorValidator = updateAuthorValidator;

    public async Task<ApiResponse<IEnumerable<AuthorDto>>> GetAllAuthorsAsync(CancellationToken token)
    {
        _logger.LogInformation("Getting authors");

        var result = await _unitOfWork.Authors.GetAllAsync();
        var mapperResult = _mapper.Map<List<AuthorDto>>(result.ToList());

        return mapperResult.Count == 0
            ? ApiResponse<IEnumerable<AuthorDto>>.Failed(mapperResult, "there are no authors")
            : ApiResponse<IEnumerable<AuthorDto>>.Success(mapperResult);
    }

    public async Task<ApiResponse<AuthorDto>> GetAuthorByIdAsync(Guid authorId, CancellationToken token)
    {
        _logger.LogInformation("Getting author with {id} author id", authorId);

        var result = await _unitOfWork.Authors.GetByIdAsync(authorId);

        return result is null
            ? ApiResponse<AuthorDto>.Failed(null, $"There is no author with {authorId} author id")
            : ApiResponse<AuthorDto>.Success(_mapper.Map<AuthorDto>(result));
    }

    public async Task<ApiResponse<AuthorDto>> CreateAuthorAsync(CreateAuthorDto createAuthor)
    {
        _logger.LogInformation("Creating author with...");
        
        var dtoValidation = await _createAuthorValidator.ValidateAsync(createAuthor);
        if (!dtoValidation.IsValid)
        {
            return ApiResponse<AuthorDto>.Failed(null, "The model is not valid",
                dtoValidation.Errors.Select(x => string.Format("{Error : {Message}", x.ErrorCode, x.ErrorMessage)));
        }

        var author = _mapper.Map<Author>(createAuthor);
        
        await _unitOfWork.Authors.AddAsync(author);
        var isCreated = await _unitOfWork.SaveAsync();

        return isCreated 
            ? ApiResponse<AuthorDto>.Success(_mapper.Map<AuthorDto>(author))
            : ApiResponse<AuthorDto>.Failed(null, "The Author can't be created");
    }

    public async Task<ApiResponse<AuthorDto>> UpdateAuthorAsync(UpdateAuthorDto updateAuthor)
    {
        _logger.LogInformation("Updating author with...");
        
        var dtoValidation = await _updateAuthorValidator.ValidateAsync(updateAuthor);
        if (!dtoValidation.IsValid)
        {
            return ApiResponse<AuthorDto>.Failed(null, "The model is not valid",
                dtoValidation.Errors.Select(x => string.Format("{Error : {Message}", x.ErrorCode, x.ErrorMessage)));
        }
        
        var author = _mapper.Map<Author>(updateAuthor);
        
        _unitOfWork.Authors.Update(author);
        var isUpdated = await _unitOfWork.SaveAsync();

        return isUpdated 
            ? ApiResponse<AuthorDto>.Success(_mapper.Map<AuthorDto>(author))
            : ApiResponse<AuthorDto>.Failed(null, "The Author can't be updated");
    }

    public async Task<ApiResponse<AuthorDto>> DeleteAuthorAsync(Guid authorId)
    {
        _logger.LogInformation("Deleting author with...");

        if (authorId == Guid.Empty)
        {
            return ApiResponse<AuthorDto>.Failed(message: "The model is not valid");
        }
        
        var authorFromDb = await _unitOfWork.Authors.GetByIdAsync(authorId);
        if (authorFromDb is null)
        {
            return ApiResponse<AuthorDto>.Failed(message: $"There is no author with {authorId} author id");
        }
        
        _unitOfWork.Authors.Delete(authorFromDb);
        var isDeleted = await _unitOfWork.SaveAsync();
        
        return isDeleted 
            ? ApiResponse<AuthorDto>.Success(_mapper.Map<AuthorDto>(authorFromDb))
            : ApiResponse<AuthorDto>.Failed(null, "The Author can't be deleted");
    }
}