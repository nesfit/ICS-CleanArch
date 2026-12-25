using CookBook.Domain.Shared.ValueObjects;

namespace CookBook.Application.Ingredients.Models;

public record IngredientUpdateRequest(
    Guid Id,
    string? Name,
    string? Description,
    ImageUrl? ImageUrl
);
