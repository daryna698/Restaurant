using Domain.Ingredients;

namespace Api.Dtos;

public record IngredientDto(
    Guid Id,
    string Name,
    DateTime CreatedAt)
{
    public static IngredientDto FromDomainModel(Ingredient ingredient)
        => new(ingredient.Id.Value, ingredient.Name, ingredient.CreatedAt);
}

public record CreateIngredientDto(string Name);