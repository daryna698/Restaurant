namespace Domain.Dishes;

public class DishImage
{
    public DishImageId Id { get; }
    public string OriginalName { get; private set; }
    public DishId DishId { get; private set; }
    public Dish? Dish { get; private set; }

    private DishImage(DishImageId id, string originalName, DishId dishId)
    {
        (Id, OriginalName, DishId) = (id, originalName, dishId);
    }

    public static DishImage New(DishImageId id, string originalName, DishId dishId)
        => new(id, originalName, dishId);
}