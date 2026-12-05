using Domain.Dishes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class DishConfiguration : IEntityTypeConfiguration<Dish>
{
    public void Configure(EntityTypeBuilder<Dish> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasConversion(x => x.Value, x => new DishId(x));

        builder.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(255);

        builder.HasIndex(x => x.Title)
            .IsUnique();

        builder.Property(x => x.Description)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(x => x.Price)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(x => x.WeightGrams)
            .IsRequired();

        builder.Property(x => x.IsVegetarian)
            .IsRequired();

        builder.Property(x => x.Category)
            .HasConversion<string>()
            .IsRequired();

        builder.OwnsOne(x => x.Attributes, ownedBuilder =>
        {
            ownedBuilder.ToJson();
        });

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.Property(x => x.UpdatedAt)
            .IsRequired(false);
    }
}