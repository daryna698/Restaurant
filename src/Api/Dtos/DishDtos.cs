using Domain.Dishes;

namespace Api.Dtos;

public record DishAttributesDto(
    int? Calories,
    int? CookingTimeMinutes,
    string? SpicyLevel)
{
    public static DishAttributesDto FromDomainModel(DishAttributes attributes)
        => new(attributes.Calories, attributes.CookingTimeMinutes, attributes.SpicyLevel);

    public DishAttributes ToDomainModel()
        => new(Calories, CookingTimeMinutes, SpicyLevel);
}

public record DishImageDto(
    Guid Id,
    string OriginalName)
{
    public static DishImageDto FromDomainModel(DishImage image)
        => new(image.Id.Value, image.OriginalName);
}

public record DishDto(
    Guid Id,
    string Title,
    string Description,
    decimal Price,
    int WeightGrams,
    bool IsVegetarian,
    DishCategory Category,
    DishAttributesDto Attributes,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    IReadOnlyList<IngredientDto> Ingredients,
    IReadOnlyList<DishImageDto> Images)
{
    public static DishDto FromDomainModel(Dish dish)
        => new(
            dish.Id.Value,
            dish.Title,
            dish.Description,
            dish.Price,
            dish.WeightGrams,
            dish.IsVegetarian,
            dish.Category,
            DishAttributesDto.FromDomainModel(dish.Attributes),
            dish.CreatedAt,
            dish.UpdatedAt,
            dish.Ingredients
                .Where(x => x.Ingredient is not null)
                .Select(x => IngredientDto.FromDomainModel(x.Ingredient!))
                .ToList(),
            dish.Images
                .Select(DishImageDto.FromDomainModel)
                .ToList());
}

public record CreateDishDto(
    string Title,
    string Description,
    decimal Price,
    int WeightGrams,
    bool IsVegetarian,
    DishCategory Category,
    DishAttributesDto? Attributes,
    IReadOnlyList<Guid> IngredientIds);

public record UpdateDishDto(
    Guid Id,
    string Title,
    string Description,
    decimal Price,
    int WeightGrams,
    bool IsVegetarian,
    DishCategory Category,
    DishAttributesDto? Attributes,
    IReadOnlyList<Guid> IngredientIds);
    