using CookBook.Domain.Recipes.Enums;
using CookBook.Domain.Recipes.ValueObjects;
using CookBook.Domain.Shared.ValueObjects;

namespace CookBook.Application.Recipes.Models;

public record RecipeResponse(
    Guid Id,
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
    Guid Id,
    Guid IngredientId,
    IngredientAmount Amount,
    MeasurementUnit Unit,
    string IngredientName,
    ImageUrl? IngredientImageUrl
);

public record RecipeReviewResponse(
    Guid Id,
    int Mark,
    string Description
);
