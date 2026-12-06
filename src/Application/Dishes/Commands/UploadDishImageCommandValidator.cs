using FluentValidation;

namespace Application.Dishes.Commands;

public class UploadDishImageCommandValidator : AbstractValidator<UploadDishImageCommand>
{
    public UploadDishImageCommandValidator()
    {
        RuleFor(x => x.DishId)
            .NotEmpty();

        RuleFor(x => x.FileName)
            .NotEmpty()
            .MaximumLength(255);

        RuleFor(x => x.FileStream)
            .NotNull()
            .Must(stream => !stream.CanSeek || stream.Length > 0)
            .WithMessage("Uploaded file must not be empty.");
    }
}
