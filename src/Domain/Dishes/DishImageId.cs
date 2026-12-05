namespace Domain.Dishes;

public record DishImageId(Guid Value)
{
    public static DishImageId Empty() => new(Guid.Empty);
    public static DishImageId New() => new(Guid.NewGuid());
    public override string ToString() => Value.ToString();
}