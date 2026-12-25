using CookBook.Domain.Shared.ValueObjects;

namespace CookBook.Application.Ingredients.Models;

public record IngredientListResponse(
    Guid Id,
    string Name,
    ImageUrl? ImageUrl
);
