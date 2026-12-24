using CookBook.Domain.Ingredients.ValueObjects;

namespace CookBook.Presentation.MauiApplication.Messages;

public record IngredientEditMessage
{
    public required IngredientId IngredientId { get; init; }
}
