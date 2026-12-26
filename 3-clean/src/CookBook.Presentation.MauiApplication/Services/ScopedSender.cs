using System.Runtime.CompilerServices;
using MediatR;

namespace CookBook.Presentation.MauiApplication.Services;

/// <summary>
/// Sends every command and query in its own scope, so with its own DbContext.
/// MAUI creates only one scope for the whole window. Without this class all screens would share one DbContext
/// and a change that was refused could be saved later by another operation.
/// </summary>
public class ScopedSender(IServiceScopeFactory scopeFactory) : ISender
{
    public async Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        return await GetMediator(scope).Send(request, cancellationToken);
    }

    public async Task Send<TRequest>(TRequest request, CancellationToken cancellationToken = default)
        where TRequest : IRequest
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        await GetMediator(scope).Send(request, cancellationToken);
    }

    public async Task<object?> Send(object request, CancellationToken cancellationToken = default)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        return await GetMediator(scope).Send(request, cancellationToken);
    }

    public async IAsyncEnumerable<TResponse> CreateStream<TResponse>(
        IStreamRequest<TResponse> request,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        await foreach (var item in GetMediator(scope).CreateStream(request, cancellationToken))
            yield return item;
    }

    public async IAsyncEnumerable<object?> CreateStream(
        object request,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        await foreach (var item in GetMediator(scope).CreateStream(request, cancellationToken))
            yield return item;
    }

    private static IMediator GetMediator(AsyncServiceScope scope) => scope.ServiceProvider.GetRequiredService<IMediator>();
}
