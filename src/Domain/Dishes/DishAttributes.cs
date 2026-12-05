namespace Domain.Dishes;

public record DishAttributes(
    int? Calories,
    int? CookingTimeMinutes,
    string? SpicyLevel)
{
    public static DishAttributes Empty() => new(null, null, null);
}