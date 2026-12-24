using CookBook.Domain.Ingredients.ValueObjects;
using CookBook.Domain.Recipes.Enums;
using CookBook.Domain.Recipes.ValueObjects;
using CookBook.Domain.Shared.ValueObjects;

namespace CookBook.Application.Recipes.Models;

public record RecipeUpdateWithIngredientsRequest(
    RecipeId Id,
    RecipeName? Name,
    string? Description,
    ImageUrl? ImageUrl,
    RecipeDuration? Duration,
    RecipeType? Type,
    IReadOnlyCollection<RecipeUpdateIngredientRequest>? Ingredients = null
);

public sealed record RecipeUpdateIngredientRequest(
    IngredientId IngredientId,
    IngredientAmount Amount,
    MeasurementUnit Unit
);

