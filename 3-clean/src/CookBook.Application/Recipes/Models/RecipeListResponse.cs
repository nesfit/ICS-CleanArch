using CookBook.Domain.Recipes.Enums;
using CookBook.Domain.Recipes.ValueObjects;
using CookBook.Domain.Shared.ValueObjects;

namespace CookBook.Application.Recipes.Models;

public record RecipeListResponse
(
    RecipeId Id,
    RecipeName Name,
    ImageUrl? ImageUrl,
    RecipeType RecipeType
);
