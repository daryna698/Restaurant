using FluentValidation;

namespace Application.Dishes.Commands;

public class UpdateDishCommandValidator : AbstractValidator<UpdateDishCommand>
{
    public UpdateDishCommandValidator()
    {
        RuleFor(x => x.DishId)
            .NotEmpty();

        RuleFor(x => x.Title)
            .NotEmpty()
            .MinimumLength(3)
            .MaximumLength(255);

        RuleFor(x => x.Description)
            .NotEmpty()
            .MinimumLength(3)
            .MaximumLength(500);

        RuleFor(x => x.Price)
            .GreaterThan(0);

        RuleFor(x => x.WeightGrams)
            .GreaterThan(0);

        RuleFor(x => x.Category)
            .IsInEnum();

        RuleFor(x => x.IngredientIds)
            .NotEmpty();

        RuleForEach(x => x.IngredientIds)
            .NotEmpty();
    }
}