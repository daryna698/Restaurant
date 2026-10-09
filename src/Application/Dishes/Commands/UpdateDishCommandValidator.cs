using FluentValidation;

namespace Application.Dishes.Commands;

public class UpdateDishCommandValidator : AbstractValidator<UpdateDishCommand>
{
    public UpdateDishCommandValidator()
    {
        RuleFor(x => x.DishId)
            .NotEmpty();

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