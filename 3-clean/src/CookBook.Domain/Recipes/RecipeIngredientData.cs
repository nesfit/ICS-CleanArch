using CookBook.Domain.Ingredients.ValueObjects;
using CookBook.Domain.Recipes.Enums;
using CookBook.Domain.Recipes.ValueObjects;

namespace CookBook.Domain.Recipes;

public sealed record RecipeIngredientData(
    IngredientId IngredientId,
    IngredientAmount Amount,
    MeasurementUnit Unit
);
