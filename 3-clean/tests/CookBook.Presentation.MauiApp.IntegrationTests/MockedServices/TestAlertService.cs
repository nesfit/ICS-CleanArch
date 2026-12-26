using CookBook.Presentation.MauiApplication.Services.Interfaces;

namespace CookBook.Presentation.MauiApp.IntegrationTests.MockedServices;

public class TestAlertService : IAlertService
{
    public bool WasCalled { get; private set; }

    public string? Message { get; private set; }

    public Task DisplayAsync(string title, string message)
    {
        WasCalled = true;
        Message = message;
        return Task.CompletedTask;
    }
}
