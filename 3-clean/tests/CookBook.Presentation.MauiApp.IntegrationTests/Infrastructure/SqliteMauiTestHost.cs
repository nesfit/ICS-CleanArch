using CommunityToolkit.Mvvm.Messaging;
using CookBook.Application;
using CookBook.Application.ExternalInterfaces;
using CookBook.Domain.Recipes;
using CookBook.Domain.Recipes.ValueObjects;
using CookBook.Infrastructure;
using CookBook.Infrastructure.Repositories;
using CookBook.Presentation.MauiApp.IntegrationTests.MockedServices;
using CookBook.Presentation.MauiApplication;
using CookBook.Presentation.MauiApplication.Services.Interfaces;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection.Extensions;
using NSubstitute;

namespace CookBook.Presentation.MauiApp.IntegrationTests.Infrastructure;

public sealed class SqliteMauiTestHost : IAsyncDisposable
{
    private readonly SqliteConnection _connection;
    private readonly ServiceProvider _serviceProvider;

    private SqliteMauiTestHost(SqliteConnection connection, ServiceProvider serviceProvider)
    {
        _connection = connection;
        _serviceProvider = serviceProvider;
    }

    public IServiceProvider Services => _serviceProvider;

    public static async Task<SqliteMauiTestHost> CreateAsync()
    {
        var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddAppServices();
        services.AddApplicationServices();

        services.AddDbContext<CookBookDbContext>(options => options.UseSqlite(connection));
        services.AddScoped<ICookBookDbContext>(provider => provider.GetRequiredService<CookBookDbContext>());
        services.AddScoped<DbContext>(provider => provider.GetRequiredService<CookBookDbContext>());
        services.AddScoped(typeof(IRepository<,>), typeof(EfRepository<,>));
        services.AddScoped<IRepository<Recipe, RecipeId>, EfRecipeRepository>();
        services.AddScoped<IRecipeRepository, EfRecipeRepository>();
        services.AddScoped<IIngredientRepository, EfIngredientRepository>();

        services.RemoveAll<IMessenger>();
        services.RemoveAll<INavigationService>();
        services.RemoveAll<IMessengerService>();
        services.RemoveAll<IAlertService>();

        services.AddSingleton<IMessenger>(_ => new WeakReferenceMessenger());
        services.AddScoped<INavigationService, TestNavigationService>();
        services.AddScoped<IMessengerService, TestMessengerService>();
        services.AddScoped<IAlertService, TestAlertService>();

        var dispatcher = Substitute.For<IDispatcher>();
        DispatcherProvider.SetCurrent(new TestDispatcherProvider(dispatcher));

        return new SqliteMauiTestHost(connection, services.BuildServiceProvider());
    }

    public async ValueTask DisposeAsync()
    {
        DispatcherProvider.SetCurrent(null);
        await _serviceProvider.DisposeAsync();
        await _connection.DisposeAsync();
    }

    private sealed class TestDispatcherProvider(IDispatcher dispatcher) : IDispatcherProvider
    {
        public IDispatcher? GetForCurrentThread() => dispatcher;

        public IDispatcher? GetForMainThread() => dispatcher;
    }
}
