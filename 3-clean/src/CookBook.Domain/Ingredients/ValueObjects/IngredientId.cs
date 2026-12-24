using CookBook.Domain.Shared;

namespace CookBook.Domain.Ingredients.ValueObjects;

public record IngredientId(Guid Value) : StronglyTypedId(Value);
