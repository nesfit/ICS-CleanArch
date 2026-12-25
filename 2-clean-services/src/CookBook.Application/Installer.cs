using CookBook.Application.Ingredients;
using CookBook.Application.Recipes;
using Microsoft.Extensions.DependencyInjection;

namespace CookBook.Application;

public static class Installer
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IngredientService>();
        services.AddScoped<RecipeService>();

        return services;
    }
}
