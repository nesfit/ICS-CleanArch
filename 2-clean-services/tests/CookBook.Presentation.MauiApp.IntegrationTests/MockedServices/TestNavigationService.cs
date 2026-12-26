using CookBook.Presentation.MauiApplication.Models;
using CookBook.Presentation.MauiApplication.Services.Interfaces;

namespace CookBook.Presentation.MauiApp.IntegrationTests.MockedServices;

public class TestNavigationService : INavigationService
{
    public bool BackNavigationCalled { get; private set; }
    public bool Navigated { get; private set; }
    public IDictionary<string, object?>? Parameters { get; private set; }

    public IReadOnlyList<(string Route, Type ViewType)> Routes => [];

    IEnumerable<RouteModel> INavigationService.Routes { get; } = [];

    public Task GoToAsync(string route)
    {
        Navigated = true;
        return Task.CompletedTask;
    }

    public Task GoToAsync(string route, IDictionary<string, object?> parameters)
    {
        Navigated = true;
        Parameters = parameters;
        return Task.CompletedTask;
    }

    public Task GoBackAsync()
    {
        BackNavigationCalled = true;
        return Task.CompletedTask;
    }
}
