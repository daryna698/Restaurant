using Application.Common.Interfaces.Repositories;
using Application.Dishes.Exceptions;
using Domain.Dishes;
using Domain.Ingredients;
using LanguageExt;
using MediatR;

namespace Application.Dishes.Commands;

public record UpdateDishCommand : IRequest<Either<DishException, Dish>>
{
    public required Guid DishId { get; init; }
    public required string Title { get; init; }
    public required string Description { get; init; }
    public required decimal Price { get; init; }
    public required int WeightGrams { get; init; }
    public required bool IsVegetarian { get; init; }
    public required DishCategory Category { get; init; }
    public DishAttributes? Attributes { get; init; }
    public required IReadOnlyList<Guid> IngredientIds { get; init; }
}

public class UpdateDishCommandHandler(
    IDishRepository dishRepository,
    IIngredientRepository ingredientRepository)
    : IRequestHandler<UpdateDishCommand, Either<DishException, Dish>>
{
    public async Task<Either<DishException, Dish>> Handle(
        UpdateDishCommand request,
        CancellationToken cancellationToken)
    {
        var dishId = new DishId(request.DishId);
        await using var transaction = await dishRepository.BeginTransactionAsync(cancellationToken);

        try
        {
            var existingDish = await dishRepository.GetById(dishId, cancellationToken);

            var result = await existingDish.MatchAsync(
                dish => UpdateEntity(dish, request, cancellationToken),
                () => new DishNotFoundException(dishId));

            if (result.IsRight)
            {
                await transaction.CommitAsync(cancellationToken);
            }
            else
            {
                await transaction.RollbackAsync(cancellationToken);
            }

            return result;
        }
        catch (Exception exception)
        {
            await transaction.RollbackAsync(cancellationToken);
            return new DishUnhandledException(dishId, exception);
        }
    }

    private async Task<Either<DishException, Dish>> UpdateEntity(
        Dish dish,
        UpdateDishCommand request,
        CancellationToken cancellationToken)
    {
        var duplicateDish = await dishRepository.GetByTitle(request.Title, cancellationToken);
        var isTitleTaken = duplicateDish.Match(
            other => other.Id != dish.Id,
            () => false);

        if (isTitleTaken)
        {
            return new DishAlreadyExistsException(dish.Id);
        }

        var requestedIngredientIds = request.IngredientIds
            .Select(id => new IngredientId(id))
            .Distinct()
            .ToList();

        var existingIngredients = await ingredientRepository.GetByIds(requestedIngredientIds, cancellationToken);
        var existingIds = existingIngredients.Select(x => x.Id).ToHashSet();
        var missingIds = requestedIngredientIds.Where(id => !existingIds.Contains(id)).ToList();

        if (missingIds.Count > 0)
        {
            return new DishGroupsNotFoundException(dish.Id, missingIds);
        }

        dish.UpdateDetails(
            request.Title,
            request.Description,
            request.Price,
            request.WeightGrams,
            request.IsVegetarian,
            request.Category,
            request.Attributes);

        dish.SyncIngredients(requestedIngredientIds);

        return await dishRepository.Update(dish, cancellationToken);
    }
}
