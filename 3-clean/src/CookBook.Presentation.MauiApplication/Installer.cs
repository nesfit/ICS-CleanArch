using CommunityToolkit.Mvvm.Messaging;
using CookBook.Presentation.MauiApplication.Services;
using CookBook.Presentation.MauiApplication.Services.Interfaces;
using CookBook.Presentation.MauiApplication.Shells;
using CookBook.Presentation.MauiApplication.ViewModels;
using MediatR;

namespace CookBook.Presentation.MauiApplication;

public static class Installer
{
    public static IServiceCollection AddAppServices(this IServiceCollection services)
    {
        services.AddSingleton<AppShell>();

        services.AddSingleton<IMessenger>(_ => WeakReferenceMessenger.Default);

        services.AddSingleton<IMessengerService, MessengerService>();
        services.AddSingleton<INavigationService, NavigationService>();
        services.AddSingleton<IAlertService, AlertService>();
        services.AddSingleton<ILocalizationService, LocalizationService>();

        services.AddSingleton<ISender, ScopedSender>();

        services.AddTransient<IngredientDetailViewModel>();
        services.AddTransient<IngredientListViewModel>();
        services.AddTransient<IngredientCreateViewModel>();
        services.AddTransient<IngredientEditViewModel>();
        
        services.AddTransient<RecipeDetailViewModel>();
        services.AddTransient<RecipeListViewModel>();
        services.AddTransient<RecipeCreateViewModel>();
        services.AddTransient<RecipeEditViewModel>();
        
        services.AddTransient<SettingsViewModel>();

        return services;
    }
}
