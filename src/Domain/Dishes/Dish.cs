using Domain.Ingredients;

namespace Domain.Dishes;

public class Dish
{
    private readonly List<DishIngredient> _ingredients = [];
    private readonly List<DishImage> _images = [];

    public DishId Id { get; }
    public string Title { get; private set; }
    public string Description { get; private set; }
    public decimal Price { get; private set; }
    public int WeightGrams { get; private set; }
    public bool IsVegetarian { get; private set; }
    public DishCategory Category { get; private set; }
    public DishAttributes Attributes { get; private set; }
    public DateTime CreatedAt { get; }
    public DateTime? UpdatedAt { get; private set; }

    public IReadOnlyCollection<DishIngredient> Ingredients => _ingredients.AsReadOnly();
    public IReadOnlyCollection<DishImage> Images => _images.AsReadOnly();

    private Dish(
        DishId id,
        string title,
        string description,
        decimal price,
        int weightGrams,
        bool isVegetarian,
        DishCategory category,
        DateTime createdAt)
    {
        Id = id;
        Title = title;
        Description = description;
        Price = price;
        WeightGrams = weightGrams;
        IsVegetarian = isVegetarian;
        Category = category;
        Attributes = DishAttributes.Empty();
        CreatedAt = createdAt;
    }

    public static Dish New(
        DishId id,
        string title,
        string description,
        decimal price,
        int weightGrams,
        bool isVegetarian,
        DishCategory category,
        DishAttributes? attributes = null,
        IEnumerable<IngredientId>? ingredientIds = null)
    {
        var dish = new Dish(
            id,
            title,
            description,
            price,
            weightGrams,
            isVegetarian,
            category,
            DateTime.UtcNow)
        {
            Attributes = attributes ?? DishAttributes.Empty()
        };

        if (ingredientIds is not null)
        {
            dish.SyncIngredients(ingredientIds);
        }

        return dish;
    }

    public void UpdateDetails(
        string title,
        string description,
        decimal price,
        int weightGrams,
        bool isVegetarian,
        DishCategory category,
        DishAttributes? attributes = null)
    {
        Title = title;
        Description = description;
        Price = price;
        WeightGrams = weightGrams;
        IsVegetarian = isVegetarian;
        Category = category;
        Attributes = attributes ?? DishAttributes.Empty();
        UpdatedAt = DateTime.UtcNow;
    }

    public void SyncIngredients(IEnumerable<IngredientId> ingredientIds)
    {
        var targetIds = ingredientIds.Distinct().ToHashSet();

        _ingredients.RemoveAll(link => !targetIds.Contains(link.IngredientId));

        var existingIds = _ingredients.Select(link => link.IngredientId).ToHashSet();
        foreach (var ingredientId in targetIds.Where(id => !existingIds.Contains(id)))
        {
            _ingredients.Add(DishIngredient.New(Id, ingredientId));
        }
    }
}
