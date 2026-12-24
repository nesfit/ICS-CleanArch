using CookBook.Domain.Shared;

namespace CookBook.Domain.Recipes.ValueObjects;

public record RecipeId(Guid Value) : StronglyTypedId(Value);
