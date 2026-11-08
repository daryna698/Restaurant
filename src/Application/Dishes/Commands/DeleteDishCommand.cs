using Application.Common.Interfaces.Repositories;
using Application.Dishes.Exceptions;
using Domain.Dishes;
using LanguageExt;
using MediatR;

namespace Application.Dishes.Commands;

public record DeleteDishCommand : IRequest<Either<DishException, Dish>>
{
    public required Guid DishId { get; init; }
}

public class DeleteDishCommandHandler(IDishRepository dishRepository)
    : IRequestHandler<DeleteDishCommand, Either<DishException, Dish>>
{
    public async Task<Either<DishException, Dish>> Handle(
        DeleteDishCommand request,
        CancellationToken cancellationToken)
    {
        var dishId = new DishId(request.DishId);
        var dish = await dishRepository.GetById(dishId, cancellationToken);

        return await dish.MatchAsync(
            d => DeleteEntity(d, cancellationToken),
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