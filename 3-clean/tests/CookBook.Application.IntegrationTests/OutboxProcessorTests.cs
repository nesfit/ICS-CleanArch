using System.Text.Json;
using CookBook.Application.IntegrationTests.Infrastructure;
using CookBook.Domain.Recipes.Events;
using CookBook.Domain.Recipes.ValueObjects;
using CookBook.Infrastructure.Outbox;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace CookBook.Application.IntegrationTests;

public class OutboxProcessorTests : BaseIntegrationTest
{
    private const int MoreThanOneBatch = 60;

    private readonly TestPublisher _publisher = new();

    [Fact]
    public async Task ValidMessage_IsPublishedAndMarkedAsDispatched()
    {
        var message = AddMessage(minute: 0);

        await ProcessAsync();

        Assert.Equal(1, _publisher.PublishedCount);
        Assert.NotNull((await LoadAsync(message)).DispatchedAt);
    }

    [Theory]
    [InlineData("CookBook.Domain.RemovedEvent, CookBook.Domain", "{}")]
    [InlineData(null, "this is not json")]
    public async Task MessagesThatCanNotBeProcessed_LeaveTheQueueAndDoNotBlockNewerOnes(string? type, string content)
    {
        for (var i = 0; i < MoreThanOneBatch; i++)
            AddMessage(minute: i, type, content);
        var newest = AddMessage(minute: MoreThanOneBatch);

        await ProcessAsync();
        await ProcessAsync();

        Assert.NotNull((await LoadAsync(newest)).DispatchedAt);
        Assert.Equal(MoreThanOneBatch, await DbContext.Set<OutboxMessage>().CountAsync(m => m.FailedAt != null));
    }

    [Fact]
    public async Task MessagesWithFailingHandler_DoNotBlockNewerOnesAndAreRetried()
    {
        var older = Enumerable.Range(0, MoreThanOneBatch).Select(i => AddMessage(minute: i)).ToList();

        _publisher.Fails = true;
        await ProcessAsync();
        var newest = AddMessage(minute: MoreThanOneBatch);

        _publisher.Fails = false;
        await ProcessAsync();
        Assert.NotNull((await LoadAsync(newest)).DispatchedAt);

        await ProcessAsync();
        foreach (var message in older)
            Assert.NotNull((await LoadAsync(message)).DispatchedAt);
    }

    private OutboxMessage AddMessage(int minute, string? type = null, string? content = null)
    {
        var message = new OutboxMessage
        {
            Type = type ?? typeof(RecipeDeletedEvent).AssemblyQualifiedName!,
            Content = content ?? JsonSerializer.Serialize(new RecipeDeletedEvent(new RecipeId(Guid.NewGuid()))),
            CreatedAt = new DateTime(2027, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddMinutes(minute)
        };
        DbContext.Add(message);

        return message;
    }

    private async Task ProcessAsync()
    {
        await DbContext.SaveChangesAsync();
        DbContext.ChangeTracker.Clear();

        await new OutboxProcessor(DbContext, _publisher, NullLogger<OutboxProcessor>.Instance).ProcessOutboxMessagesAsync();
        DbContext.ChangeTracker.Clear();
    }

    private async Task<OutboxMessage> LoadAsync(OutboxMessage message)
        => await DbContext.Set<OutboxMessage>().AsNoTracking().SingleAsync(m => m.Id == message.Id);

    private sealed class TestPublisher : IPublisher
    {
        public bool Fails { get; set; }
        public int PublishedCount { get; private set; }

        public Task Publish(object notification, CancellationToken cancellationToken = default)
        {
            if (Fails)
                throw new InvalidOperationException("The mail server is not available.");

            PublishedCount++;
            return Task.CompletedTask;
        }

        public Task Publish<TNotification>(TNotification notification, CancellationToken cancellationToken = default)
            where TNotification : INotification
            => Publish((object)notification, cancellationToken);
    }
}
