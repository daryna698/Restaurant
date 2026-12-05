using Domain.Ingredients;

namespace Domain.Dishes;

public class DishIngredient
{
    public DishId DishId { get; private set; }
    public Dish? Dish { get; private set; }

    public IngredientId IngredientId { get; private set; }
    public Ingredient? Ingredient { get; private set; }

    private DishIngredient()
    {
        DishId = DishId.Empty();
        IngredientId = IngredientId.Empty();
    }

    private DishIngredient(DishId dishId, IngredientId ingredientId)
    {
        DishId = dishId;
        IngredientId = ingredientId;
    }

    public static DishIngredient New(DishId dishId, IngredientId ingredientId)
        => new(dishId, ingredientId);
}