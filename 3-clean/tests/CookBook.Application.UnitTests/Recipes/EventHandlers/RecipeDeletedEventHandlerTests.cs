using CookBook.Application.ExternalInterfaces;
using CookBook.Application.Recipes.EventHandlers;
using CookBook.Domain.Recipes.Events;
using CookBook.Domain.Recipes.ValueObjects;
using NSubstitute;

namespace CookBook.Application.UnitTests.Recipes.EventHandlers;

public class RecipeDeletedEventHandlerTests
{
    [Fact]
    public async Task Handle_Should_Call_SendEmailAsync()
    {
        // Arrange
        var emailSenderMock = Substitute.For<IEmailSender>();
        var handler = new RecipeDeletedEventHandler(emailSenderMock);
        var recipeId = new RecipeId(Guid.NewGuid());
        var notification = new RecipeDeletedEvent(recipeId);

        // Act
        await handler.Handle(notification, CancellationToken.None);

        // Assert
        await emailSenderMock.Received(1).SendEmailAsync(
            "to@test.com",
            "from@test.com",
            $"Recipe {notification.RecipeId} was deleted",
            $"Recipe {notification.RecipeId} was deleted.");
    }
}
