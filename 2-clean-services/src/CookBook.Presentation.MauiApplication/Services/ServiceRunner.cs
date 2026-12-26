namespace CookBook.Presentation.MauiApplication.Services;

/// <summary>
/// Runs one operation of a service of the application layer in its own scope, so with its own DbContext.
/// MAUI creates only one scope for the whole window. Without this class all screens would share one DbContext
/// and a change that was refused could be saved later by another operation.
/// </summary>
public class ServiceRunner<TService>(IServiceScopeFactory scopeFactory)
    where TService : notnull
{
    public async Task<TResult> RunAsync<TResult>(Func<TService, Task<TResult>> operation)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var service = scope.ServiceProvider.GetRequiredService<TService>();
        return await operation(service);
    }
}
