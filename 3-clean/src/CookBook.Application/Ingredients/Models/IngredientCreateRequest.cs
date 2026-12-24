using CookBook.Domain.Shared.ValueObjects;

namespace CookBook.Application.Ingredients.Models;

public record IngredientCreateRequest(
    string Name,
    string? Description,
    ImageUrl? ImageUrl
);
