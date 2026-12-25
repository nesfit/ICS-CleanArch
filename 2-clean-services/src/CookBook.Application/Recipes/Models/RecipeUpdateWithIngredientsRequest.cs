using CookBook.Domain.Recipes.Enums;
using CookBook.Domain.Recipes.ValueObjects;
using CookBook.Domain.Shared.ValueObjects;

namespace CookBook.Application.Recipes.Models;

public record RecipeUpdateWithIngredientsRequest(
    Guid Id,
    RecipeName? Name,
    string? Description,
    ImageUrl? ImageUrl,
    RecipeDuration? Duration,
    RecipeType? Type,
    IReadOnlyCollection<RecipeUpdateIngredientRequest>? Ingredients = null
);

public sealed record RecipeUpdateIngredientRequest(
    Guid IngredientId,
    IngredientAmount Amount,
    MeasurementUnit Unit
);

