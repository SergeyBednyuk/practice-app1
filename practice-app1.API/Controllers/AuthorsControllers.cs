using Microsoft.AspNetCore.Mvc;
using practice_app1.BLL.DTOs;
using practice_app1.BLL.ServicesInterfases;

namespace practice_app1.API.Controllers;

[ApiController]
[Route("api/authors")]
public class AuthorsControllers(ILogger<AuthorsControllers> logger, IAuthorService authorService) : ControllerBase
{
    private readonly ILogger<AuthorsControllers> _logger = logger;
    private readonly IAuthorService _authorService = authorService;

    [HttpGet]
    public async Task<IActionResult> GetAuthors(CancellationToken token)
    {
        _logger.LogInformation("Getting all orders...");

        var result = await _authorService.GetAllAuthorsAsync(token);

        if (result.IsSuccess)
        {
            return Ok(result);
        }

        if (!result.IsSuccess)
        {
            _logger.LogWarning("There are no authors in the db");
            return NotFound(result);
        }

        _logger.LogWarning("Errors list : {errors}", string.Join(", ", result.Message));
        return BadRequest(result);
    }
    
    [HttpGet]
    [Route("{authorId:guid}")]
    public async Task<IActionResult> GetAuthor(Guid authorId, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Getting author...");

        var result = await _authorService.GetAuthorByIdAsync(authorId, cancellationToken);

        if (result.IsSuccess)
        {
            return Ok(result);
        }

        if (!result.IsSuccess)
        {
            _logger.LogWarning("There is no author with this id");
            return NotFound(result);
        }

        _logger.LogWarning("Errors list : {errors}", string.Join(", ", result.Message));
        return BadRequest(result);
    }

    [HttpPost]
    public async Task<IActionResult> GetAuthor([FromBody] CreateAuthorDto createAuthor, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Creating author request started...");
        
        var result = await _authorService.CreateAuthorAsync(createAuthor);
        
        if (result.IsSuccess)
        {
            return Ok(result);
        }

        if (!result.IsSuccess)
        {
            _logger.LogWarning("There is no author with this id");
            return NotFound(result);
        }

        _logger.LogWarning("Errors list : {errors}", string.Join(", ", result.Message));
        return BadRequest(result);
    }
}