using CookBook.Application.Ingredients.Models;
using CookBook.Domain.Ingredients;
using CookBook.Domain.Ingredients.ValueObjects;
using Gridify;

namespace CookBook.Application.Ingredients;

/// <summary>
/// The fields that can be used in a filter and in sorting. Fields that are not listed here are refused.
/// A field does not have to be a property, any expression that can be translated to SQL is possible.
/// </summary>
public static class GridifyMapper
{
    public const string NameIgnoreCase = nameof(NameIgnoreCase);
    public const string NameWithoutSpaces = nameof(NameWithoutSpaces);
    public const string HasDescription = nameof(HasDescription);
    public const string HasImage = nameof(HasImage);

    public static readonly IGridifyMapper<Ingredient> IngredientGridifyMapper = new GridifyMapper<Ingredient>()
        .AddMap(nameof(IngredientListResponse.Id), i => i.Id, value => new IngredientId(Guid.Parse(value)))
        .AddMap(nameof(IngredientListResponse.Name), i => i.Name)
        .AddMap(NameIgnoreCase, i => i.Name.ToUpper())
        .AddMap(NameWithoutSpaces, i => i.Name.Replace(" ", ""))
        .AddMap(HasDescription, i => i.Description != null)
        .AddMap(HasImage, i => i.ImageUrl != null);
}
