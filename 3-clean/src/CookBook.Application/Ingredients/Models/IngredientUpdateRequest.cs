using CookBook.Domain.Ingredients.ValueObjects;
using CookBook.Domain.Shared.ValueObjects;

namespace CookBook.Application.Ingredients.Models;

public record IngredientUpdateRequest(
    IngredientId Id,
    string? Name,
    string? Description,
    ImageUrl? ImageUrl
);
