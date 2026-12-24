using CookBook.Domain.Ingredients;
using CookBook.Domain.Ingredients.ValueObjects;
using CookBook.Domain.Shared.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CookBook.Infrastructure.Configurations;

public sealed class IngredientConfiguration : IEntityTypeConfiguration<Ingredient>
{
    public void Configure(EntityTypeBuilder<Ingredient> builder)
    {
        builder.Property(x => x.Id)
            .HasConversion(
                id => id.Value,
                value => new IngredientId(value)
            );

        builder.Property(x => x.ImageUrl)
            .HasConversion(
                value => value!.Value,
                value => ImageUrl.CreateObject(value).Value
            );
    }
}



