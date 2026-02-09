using FluentValidation;
using practice_app1.BLL.DTOs;

namespace practice_app1.BLL.Validators;

public class CreateAuthorDtoValidator : AbstractValidator<CreateAuthorDto>
{
    public CreateAuthorDtoValidator()
    {
        RuleFor(x => x.AuthorName).NotEmpty().WithMessage("AuthorName cannot be empty");
    }
}