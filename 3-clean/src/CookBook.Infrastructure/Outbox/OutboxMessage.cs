namespace CookBook.Infrastructure.Outbox;

public class OutboxMessage
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required string Type { get; set; }           // Event type (e.g. "RecipeNameUpdatedEvent")
    public required string Content { get; set; }        // JSON payload
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? DispatchedAt { get; set; } // null = not yet sent
    public int FailedAttempts { get; set; }
    public DateTime? FailedAt { get; set; }     // not null = given up, kept in the table only for investigation
}
