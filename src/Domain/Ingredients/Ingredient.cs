using Domain.Dishes;

namespace Domain.Ingredients;

public class Ingredient
{
    private readonly List<DishIngredient> _dishes = [];

    public IngredientId Id { get; }
    public string Name { get; private set; }
    public DateTime CreatedAt { get; }

    public IReadOnlyCollection<DishIngredient> Dishes => _dishes.AsReadOnly();

    private Ingredient(IngredientId id, string name, DateTime createdAt)
    {
        (Id, Name, CreatedAt) = (id, name, createdAt);
    }

    public static Ingredient New(IngredientId id, string name)
        => new(id, name, DateTime.UtcNow);
}