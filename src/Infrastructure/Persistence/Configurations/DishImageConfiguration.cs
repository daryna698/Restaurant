using Domain.Dishes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class DishImageConfiguration : IEntityTypeConfiguration<DishImage>
{
    public void Configure(EntityTypeBuilder<DishImage> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasConversion(x => x.Value, x => new DishImageId(x));

        builder.Property(x => x.OriginalName)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(x => x.DishId)
            .HasConversion(x => x.Value, x => new DishId(x));

        builder.HasOne(x => x.Dish)
            .WithMany(x => x.Images)
            .HasForeignKey(x => x.DishId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}