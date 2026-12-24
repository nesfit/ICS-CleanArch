using CookBook.Domain.Shared;

namespace CookBook.Domain.Recipes.ValueObjects;

public record RecipeIngredientId(Guid Value) : StronglyTypedId(Value);
