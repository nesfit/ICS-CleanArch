using CookBook.Domain.Recipes;
using CookBook.Domain.Recipes.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CookBook.Infrastructure.Configurations;

public sealed class RecipeReviewConfiguration : IEntityTypeConfiguration<RecipeReview>
{
    public void Configure(EntityTypeBuilder<RecipeReview> builder)
    {
        // Ids are created in the domain, not by the database.
        builder.Property(x => x.Id).ValueGeneratedNever();

        builder.HasKey(x => new { x.RecipeId, x.Id });

        builder.Property(x => x.Mark)
            .IsRequired();

        builder.Property(x => x.Description)
            .HasMaxLength(Recipe.MaxReviewDescriptionLength)
            .IsRequired();
    }
}
