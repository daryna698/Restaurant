using Domain.Dishes;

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

public class DishUnhandledException(DishId dishId, Exception? innerException = null)
    : DishException(dishId, $"Unhandled exception under id {dishId}", innerException);