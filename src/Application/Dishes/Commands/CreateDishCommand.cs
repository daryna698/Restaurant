using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Services;
using Application.Dishes.Exceptions;
using Domain.Dishes;
using Domain.Ingredients;
using LanguageExt;
using MediatR;

namespace Application.Dishes.Commands;

public record CreateDishCommand : IRequest<Either<DishException, Dish>>
{
    public required string Title { get; init; }
    public required string Description { get; init; }
    public required decimal Price { get; init; }
    public required int WeightGrams { get; init; }
    public required bool IsVegetarian { get; init; }
    public required DishCategory Category { get; init; }
    public DishAttributes? Attributes { get; init; }
    public required IReadOnlyList<Guid> IngredientIds { get; init; }
}

public class CreateDishCommandHandler(
    IDishRepository dishRepository,
    IIngredientRepository ingredientRepository,
    INotificationService notificationService)
    : IRequestHandler<CreateDishCommand, Either<DishException, Dish>>
{
    public async Task<Either<DishException, Dish>> Handle(
        CreateDishCommand request,
        CancellationToken cancellationToken)
    {
        var existingDish = await dishRepository.GetByTitle(request.Title, cancellationToken);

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
            var requestedIngredientIds = request.IngredientIds
                .Select(id => new IngredientId(id))
                .Distinct()
                .ToList();

            var existingIngredients = await ingredientRepository.GetByIds(requestedIngredientIds, cancellationToken);
            var existingIds = existingIngredients.Select(x => x.Id).ToHashSet();
            var missingIds = requestedIngredientIds.Where(id => !existingIds.Contains(id)).ToList();

            if (missingIds.Count > 0)
            {
                return new DishGroupsNotFoundException(DishId.Empty(), missingIds);
            }

            var dish = Dish.New(
                DishId.New(),
                request.Title,
                request.Description,
                request.Price,
                request.WeightGrams,
                request.IsVegetarian,
                request.Category,
                request.Attributes,
                requestedIngredientIds);

            var createdDish = await dishRepository.Add(dish, cancellationToken);

            await notificationService.NotifyDishCreatedAsync(
                createdDish.Id,
                createdDish.Title,
                cancellationToken);

            return createdDish;
        }
        catch (Exception exception)
        {
            return new DishUnhandledException(DishId.Empty(), exception);
        }
    }
}