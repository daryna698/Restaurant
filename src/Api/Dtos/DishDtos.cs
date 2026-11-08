using Domain.Dishes;

namespace Api.Dtos;

public record DishDto(
    Guid Id,
    string Name,
    decimal Price,
    int WeightGrams,
    bool IsVegetarian,
    DishCategory Category,
    DateTime CreatedAt)
{
    public static DishDto FromDomainModel(Dish dish)
        => new(dish.Id.Value, dish.Name, dish.Price, dish.WeightGrams, dish.IsVegetarian, dish.Category, dish.CreatedAt);
}

public record CreateDishDto(
    string Name,
    decimal Price,
    int WeightGrams,
    bool IsVegetarian,
    DishCategory Category);

public record UpdateDishDto(
    string Name,
    decimal Price,
    int WeightGrams,
    bool IsVegetarian,
    DishCategory Category);