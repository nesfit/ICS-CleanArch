using CookBook.Domain.Recipes;
using CookBook.Domain.Recipes.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CookBook.Infrastructure.Configurations;

public sealed class RecipeIngredientConfiguration : IEntityTypeConfiguration<RecipeIngredient>
{
    public void Configure(EntityTypeBuilder<RecipeIngredient> builder)
    {
        // Ids are created in the domain, not by the database.
        builder.Property(x => x.Id).ValueGeneratedNever();

        builder.HasKey(x => new { x.RecipeId, x.Id });

        builder.Property(x => x.Amount)
            .HasConversion(
                value => value.Value,
                value => IngredientAmount.CreateObject(value).Value
            )
            .IsRequired();

        builder.HasOne(x => x.Ingredient)
            .WithMany()
            .HasForeignKey(x => x.IngredientId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

