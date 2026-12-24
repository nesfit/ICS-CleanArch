using CookBook.Domain.Ingredients;
using CookBook.Domain.Shared.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CookBook.Infrastructure.Configurations;

public sealed class IngredientConfiguration : IEntityTypeConfiguration<Ingredient>
{
    public void Configure(EntityTypeBuilder<Ingredient> builder)
    {
        // Ids are created in the domain, not by the database.
        builder.Property(x => x.Id).ValueGeneratedNever();

        builder.Property(x => x.ImageUrl)
            .HasConversion(
                value => value!.Value,
                value => ImageUrl.CreateObject(value).Value
            );
    }
}



