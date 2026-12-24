using System.Text.Json;
using CookBook.Domain.Shared;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CookBook.Infrastructure.Outbox;

public class OutboxProcessor
{
    private const int BatchSize = 50;
    private readonly CookBookDbContext dbContext;
    private readonly IPublisher publisher;
    private readonly ILogger<OutboxProcessor> logger;

    public OutboxProcessor(CookBookDbContext dbContext, IPublisher publisher, ILogger<OutboxProcessor> logger)
    {
        this.dbContext = dbContext;
        this.publisher = publisher;
        this.logger = logger;
    }

    public async Task ProcessOutboxMessagesAsync(CancellationToken cancellationToken = default)
    {
        var messages = await dbContext.OutboxMessages
            .Where(x => x.DispatchedAt == null && x.FailedAt == null)
            // Messages that failed before go last, so that they do not block the newer ones.
            .OrderBy(x => x.FailedAttempts)
            .ThenBy(x => x.CreatedAt)
            .Take(BatchSize)
            .ToListAsync(cancellationToken);

        foreach (var message in messages)
        {
            try
            {
                var eventType = Type.GetType(message.Type);
                if (eventType == null)
                {
                    logger.LogWarning("Unknown outbox event type {EventType} for message {MessageId}", message.Type, message.Id);
                    GiveUp(message);
                    continue;
                }

                var domainEvent = JsonSerializer.Deserialize(message.Content, eventType) as IDomainEvent;
                if (domainEvent == null)
                {
                    logger.LogWarning("Failed to deserialize outbox message {MessageId} to {EventType}", message.Id, eventType.Name);
                    GiveUp(message);
                    continue;
                }

                await publisher.Publish(domainEvent, cancellationToken);

                message.DispatchedAt = DateTime.UtcNow;
            }
            catch (JsonException ex)
            {
                logger.LogError(ex, "Outbox message {MessageId} has invalid content", message.Id);
                GiveUp(message);
            }
            catch (Exception ex) when (ex is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
            {
                logger.LogError(ex, "Error while dispatching outbox message {MessageId}", message.Id);

                // The handler may succeed next time, for example when the mail server is available again.
                message.FailedAttempts++;
            }
        }

        if (dbContext.ChangeTracker.HasChanges())
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }

    // The message can never be processed, so it leaves the queue. Otherwise a full batch of such messages would block all newer ones.
    private static void GiveUp(OutboxMessage message) => message.FailedAt = DateTime.UtcNow;
}
