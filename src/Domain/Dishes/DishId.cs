namespace Domain.Dishes;

public record DishId(Guid Value)
{
    public static DishId Empty() => new(Guid.Empty);
    public static DishId New() => new(Guid.NewGuid());
    public override string ToString() => Value.ToString();
}