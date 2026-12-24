using CookBook.Domain.Ingredients.ValueObjects;
using CookBook.Domain.Shared.ValueObjects;

namespace CookBook.Application.Ingredients.Models;

public record IngredientListResponse(
    IngredientId Id,
    string Name,
    ImageUrl? ImageUrl
);
