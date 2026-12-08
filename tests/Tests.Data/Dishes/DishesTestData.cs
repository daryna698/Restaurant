using Domain.Dishes;
using Domain.Ingredients;

namespace Tests.Data.Dishes;

public static class DishesTestData
{
    public static Dish FirstTestDish(IEnumerable<IngredientId>? ingredientIds = null) => Dish.New(
        DishId.New(),
        "First test dish",
        "First test dish description with fresh ingredients",
        120m,
        250,
        true,
        DishCategory.Soup,
        new DishAttributes(320, 25, "Mild"),
        ingredientIds);

    public static Dish SecondTestDish(IEnumerable<IngredientId>? ingredientIds = null) => Dish.New(
        DishId.New(),
        "Second test dish",
        "Second test dish description for main course",
        240m,
        350,
        false,
        DishCategory.MainCourse,
        new DishAttributes(580, 40, "Medium"),
        ingredientIds);

    public static Dish ThirdTestDish(IEnumerable<IngredientId>? ingredientIds = null) => Dish.New(
        DishId.New(),
        "Third test dish",
        "Third test dish description for updated item",
        95m,
        180,
        true,
        DishCategory.Dessert,
        new DishAttributes(410, 15, "None"),
        ingredientIds);
}