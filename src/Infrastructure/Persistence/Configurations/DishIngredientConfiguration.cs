using Domain.Dishes;
using Domain.Ingredients;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class DishIngredientConfiguration : IEntityTypeConfiguration<DishIngredient>
{
    public void Configure(EntityTypeBuilder<DishIngredient> builder)
    {
        builder.HasKey(x => new { x.DishId, x.IngredientId });

        builder.Property(x => x.DishId)
            .HasConversion(x => x.Value, x => new DishId(x));

        builder.Property(x => x.IngredientId)
            .HasConversion(x => x.Value, x => new IngredientId(x));

        builder.HasOne(x => x.Dish)
            .WithMany(x => x.Ingredients)
            .HasForeignKey(x => x.DishId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Ingredient)
            .WithMany(x => x.Dishes)
            .HasForeignKey(x => x.IngredientId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}