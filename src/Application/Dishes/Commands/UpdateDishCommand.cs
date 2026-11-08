using Application.Common.Interfaces.Repositories;
using Application.Dishes.Exceptions;
using Domain.Dishes;
using LanguageExt;
using MediatR;
using Unit = LanguageExt.Unit;

namespace Application.Dishes.Commands;

public record UpdateDishCommand : IRequest<Either<DishException, Dish>>
{
    public required Guid DishId { get; init; }
    public required string Name { get; init; }
    public required decimal Price { get; init; }
    public required int WeightGrams { get; init; }
    public required bool IsVegetarian { get; init; }
    public required DishCategory Category { get; init; }
}

public class UpdateDishCommandHandler(IDishRepository dishRepository)
    : IRequestHandler<UpdateDishCommand, Either<DishException, Dish>>
{
    public async Task<Either<DishException, Dish>> Handle(
        UpdateDishCommand request,
        CancellationToken cancellationToken)
    {
        var dishId = new DishId(request.DishId);
        var dish = await dishRepository.GetById(dishId, cancellationToken);

        return await dish.MatchAsync(
            d => CheckDuplicates(d.Id, request.Name, cancellationToken)
                .BindAsync(_ => UpdateEntity(d, request, cancellationToken)),
            () => new DishNotFoundException(dishId));
    }

    private async Task<Either<DishException, Unit>> CheckDuplicates(
        DishId currentDishId,
        string name,
        CancellationToken cancellationToken)
    {
        var dish = await dishRepository.GetByName(name, cancellationToken);

        return dish.Match<Either<DishException, Unit>>(
            d => d.Id == currentDishId ? Unit.Default : new DishAlreadyExistsException(d.Id),
            () => Unit.Default);
    }

    private async Task<Either<DishException, Dish>> UpdateEntity(
        Dish dish,
        UpdateDishCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            dish.UpdateDetails(
                request.Name,
                request.Price,
                request.WeightGrams,
                request.IsVegetarian,
                request.Category);

            return await dishRepository.Update(dish, cancellationToken);
        }
        catch (Exception exception)
        {
            return new DishUnhandledException(dish.Id, exception);
        }
    }
}