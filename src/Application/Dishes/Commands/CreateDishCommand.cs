using Application.Common.Interfaces.Repositories;
using Application.Dishes.Exceptions;
using Domain.Dishes;
using LanguageExt;
using MediatR;

namespace Application.Dishes.Commands;

public record CreateDishCommand : IRequest<Either<DishException, Dish>>
{
    public required string Name { get; init; }
    public required decimal Price { get; init; }
    public required int WeightGrams { get; init; }
    public required bool IsVegetarian { get; init; }
    public required DishCategory Category { get; init; }
}

public class CreateDishCommandHandler(IDishRepository dishRepository)
    : IRequestHandler<CreateDishCommand, Either<DishException, Dish>>
{
    public async Task<Either<DishException, Dish>> Handle(
        CreateDishCommand request,
        CancellationToken cancellationToken)
    {
        var existingDish = await dishRepository.GetByName(request.Name, cancellationToken);

        return await existingDish.MatchAsync(
            d => new DishAlreadyExistsException(d.Id),
            () => CreateEntity(request, cancellationToken));
    }

    private async Task<Either<DishException, Dish>> CreateEntity(
        CreateDishCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            var dish = Dish.New(
                DishId.New(),
                request.Name,
                request.Price,
                request.WeightGrams,
                request.IsVegetarian,
                request.Category);

            return await dishRepository.Add(dish, cancellationToken);
        }
        catch (Exception exception)
        {
            return new DishUnhandledException(DishId.Empty(), exception);
        }
    }
}