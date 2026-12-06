using Domain.Dishes;
using Domain.Ingredients;

namespace Application.Dishes.Exceptions;

public abstract class DishException(DishId dishId, string message, Exception? innerException = null)
    : Exception(message, innerException)
{
    public DishId DishId { get; } = dishId;
}

public class DishAlreadyExistsException(DishId dishId)
    : DishException(dishId, $"Dish already exists under id {dishId}");

public class DishNotFoundException(DishId dishId)
    : DishException(dishId, $"Dish not found under id {dishId}");

public class DishGroupsNotFoundException(DishId dishId, IReadOnlyList<IngredientId> missingIngredientIds)
    : DishException(dishId, $"Ingredients not found: {string.Join(", ", missingIngredientIds)}")
{
    public IReadOnlyList<IngredientId> MissingIngredientIds { get; } = missingIngredientIds;
}

public class DishUnhandledException(DishId dishId, Exception? innerException = null)
    : DishException(dishId, $"Unhandled exception under id {dishId}", innerException);