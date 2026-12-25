namespace CookBook.Presentation.MauiApplication.Messages;

public record IngredientEditMessage
{
    public required Guid IngredientId { get; init; }
}
