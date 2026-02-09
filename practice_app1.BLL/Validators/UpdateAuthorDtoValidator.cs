using FluentValidation;
using practice_app1.BLL.DTOs;

namespace practice_app1.BLL.Validators;

public class UpdateAuthorDtoValidator : AbstractValidator<UpdateAuthorDto>
{
    public UpdateAuthorDtoValidator()
    {
        RuleFor(x => x.AuthorName).NotEmpty().WithMessage("AuthorName cannot be empty");
    }
}