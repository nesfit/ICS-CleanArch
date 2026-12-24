using CookBook.Domain.Ingredients.ValueObjects;
using CookBook.Domain.Recipes.Enums;
using CookBook.Domain.Recipes.ValueObjects;
using CookBook.Domain.Shared.ValueObjects;

namespace CookBook.Application.Recipes.Models;

public record RecipeResponse(
    RecipeId Id,
    RecipeName Name,
    string? Description,
    ImageUrl? ImageUrl,
    RecipeDuration Duration,
    RecipeType Type,
    ICollection<RecipeIngredientResponse> Ingredients,
    ICollection<RecipeReviewResponse> Reviews,
    decimal? AverageMark
);

public record RecipeIngredientResponse(
    RecipeIngredientId Id,
    IngredientId IngredientId,
    IngredientAmount Amount,
    MeasurementUnit Unit,
    string IngredientName,
    ImageUrl? IngredientImageUrl
);

public record RecipeReviewResponse(
    RecipeReviewId Id,
    int Mark,
    string Description
);
