using Application.Common.Interfaces.Repositories;
using Application.Dishes.Exceptions;
using Domain.Dishes;
using FluentValidation;
using LanguageExt;
using MediatR;

namespace Application.Dishes.Commands;

public record DeleteDishCommand : IRequest<Either<DishException, Dish>>
{
    public required Guid DishId { get; init; }
}

public class DeleteDishCommandValidator : AbstractValidator<DeleteDishCommand>
{
    public DeleteDishCommandValidator()
    {
        RuleFor(x => x.DishId)
            .NotEmpty();
    }
}

public class DeleteDishCommandHandler(IDishRepository dishRepository)
    : IRequestHandler<DeleteDishCommand, Either<DishException, Dish>>
{
    public async Task<Either<DishException, Dish>> Handle(
        DeleteDishCommand request,
        CancellationToken cancellationToken)
    {
        var dishId = new DishId(request.DishId);
        var existingDish = await dishRepository.GetById(dishId, cancellationToken);

        return await existingDish.MatchAsync(
            dish => DeleteEntity(dish, cancellationToken),
            () => new DishNotFoundException(dishId));
    }

    private async Task<Either<DishException, Dish>> DeleteEntity(
        Dish dish,
        CancellationToken cancellationToken)
    {
        try
        {
            await dishRepository.Delete(dish, cancellationToken);
            return dish;
        }
        catch (Exception exception)
        {
            return new DishUnhandledException(dish.Id, exception);
        }
    }
}