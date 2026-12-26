using CookBook.Application.Recipes.Models;
using CookBook.Domain.Recipes;
using CookBook.Domain.Recipes.ValueObjects;
using Gridify;

namespace CookBook.Application.Recipes;

/// <summary>
/// The fields that can be used in a filter and in sorting. Fields that are not listed here are refused.
/// The names come from the response, so that the client can filter by what it sees.
/// </summary>
public static class GridifyMapper
{
    public const string NameIgnoreCase = nameof(NameIgnoreCase);

    public static readonly IGridifyMapper<Recipe> RecipeGridifyMapper = new GridifyMapper<Recipe>()
        .AddMap(nameof(RecipeListResponse.Id), r => r.Id, value => new RecipeId(Guid.Parse(value)))
        // Gridify removes a cast and would then see a RecipeName instead of a text. The operator `??` keeps the cast,
        // and it does not get to SQL, because the name is mandatory.
        .AddMap(nameof(RecipeListResponse.Name), r => (string)r.Name ?? "")
        .AddMap(NameIgnoreCase, r => ((string)r.Name).ToUpper())
        .AddMap(nameof(RecipeListResponse.RecipeType), r => r.Type)
        .AddMap(nameof(Recipe.Duration), r => r.Duration, value => RecipeDuration.CreateObject(TimeSpan.Parse(value)).Value)
        .AddMap(nameof(Recipe.CreatedAt), r => r.CreatedAt)
        .AddMap(nameof(Recipe.ModifiedAt), r => r.ModifiedAt);
}
