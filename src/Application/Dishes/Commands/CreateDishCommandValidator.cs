using FluentValidation;

namespace Application.Dishes.Commands;

public class CreateDishCommandValidator : AbstractValidator<CreateDishCommand>
{
    public CreateDishCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Назва страви не може бути порожньою")
            .MinimumLength(3).MaximumLength(100);

        RuleFor(x => x.Price)
            .InclusiveBetween(0.01m, 100000m);

        RuleFor(x => x.WeightGrams)
            .InclusiveBetween(1, 5000);

        RuleFor(x => x.Category)
            .IsInEnum().WithMessage("Оберіть коректну категорію страви");
    }
}
