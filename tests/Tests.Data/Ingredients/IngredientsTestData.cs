using Domain.Ingredients;

namespace Tests.Data.Ingredients;

public static class IngredientsTestData
{
    public static Ingredient FirstTestIngredient() => Ingredient.New(
        IngredientId.New(),
        "First test ingredient");

    public static Ingredient SecondTestIngredient() => Ingredient.New(
        IngredientId.New(),
        "Second test ingredient");

    public static Ingredient ThirdTestIngredient() => Ingredient.New(
        IngredientId.New(),
        "Third test ingredient");
}