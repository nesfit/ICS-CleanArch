using CookBook.Domain.Ingredients.ValueObjects;
using CookBook.Domain.Recipes.Enums;
using CookBook.Domain.Recipes.ValueObjects;
using CookBook.Domain.Shared.ValueObjects;

namespace CookBook.Application.Recipes.Models;

public record RecipeCreateRequest(
    RecipeName Name,
    string? Description,
    ImageUrl? ImageUrl,
    RecipeDuration Duration,
    RecipeType Type,
    IReadOnlyCollection<RecipeCreateIngredientRequest>? Ingredients = null
);

public sealed record RecipeCreateIngredientRequest(
    IngredientId IngredientId,
    IngredientAmount Amount,
    MeasurementUnit Unit
);
