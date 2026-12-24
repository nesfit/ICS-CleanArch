using CookBook.Domain.Shared;

namespace CookBook.Domain.Recipes.ValueObjects;

public record RecipeReviewId(Guid Value) : StronglyTypedId(Value);
