using Domain.Dishes;

namespace Tests.Data.Dishes;

public static class DishesTestData
{
    public static Dish FirstTestDish() => Dish.New(
        DishId.New(),
        "First test dish",
        120m,
        250,
        true,
        DishCategory.Soup);

    public static Dish SecondTestDish() => Dish.New(
        DishId.New(),
        "Second test dish",
        240m,
        350,
        false,
        DishCategory.MainCourse);

    public static Dish ThirdTestDish() => Dish.New(
        DishId.New(),
        "Third test dish",
        95m,
        180,
        true,
        DishCategory.Dessert);
}