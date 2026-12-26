using CookBook.Application.ExternalInterfaces;
using CookBook.Domain.Recipes;
using CookBook.Infrastructure.Factories;
using CookBook.Infrastructure.Interceptors;
using CookBook.Infrastructure.Migrator;
using CookBook.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace CookBook.Infrastructure;

public static class Installer
{
    public static IServiceCollection AddInfraServices(this IServiceCollection services, DbOptions options)
    {
        services.AddSingleton(options);
        services.AddSingleton<IOptions<DbOptions>>(sp => Options.Create(sp.GetRequiredService<DbOptions>()));
        
        services.AddScoped<IDbMigrator, DbMigrator>();
        services.AddScoped<IDbSeeder, DbSeeder>();
        services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));
        // Recipes need their own repository, which also loads the ingredients and reviews.
        services.AddScoped<IRepository<Recipe>, EfRecipeRepository>();
        services.AddScoped<IRecipeRepository, EfRecipeRepository>();
        services.AddScoped<IIngredientRepository, EfIngredientRepository>();
        
        services.AddSingleton<IDbContextFactory<CookBookDbContext>>(sp =>
            new DbContextSqLiteFactory(sp.GetRequiredService<DbOptions>().DatabaseFilePath));
        services.AddDbContext<CookBookDbContext>((sp, contextOptions) =>
        {
            var dbOptions = sp.GetRequiredService<DbOptions>();
            contextOptions.UseSqlite($"Data Source={dbOptions.DatabaseFilePath}");
            contextOptions.AddCreatedDateUpdatedDateInterceptor(sp);
        });
        
        services.AddScoped<ICookBookDbContext>(sp => sp.GetRequiredService<CookBookDbContext>());
        services.AddSingleton<CreatedDateUpdatedDateInterceptor>();
        
        return services;
    }
    
    private static void AddCreatedDateUpdatedDateInterceptor(this DbContextOptionsBuilder dbContextOptionsBuilder,
        IServiceProvider serviceProvider)
    {
        var interceptor = serviceProvider.GetService<CreatedDateUpdatedDateInterceptor>();

        if (interceptor != null)
        {
            dbContextOptionsBuilder.AddInterceptors(interceptor);
        }
    }
}
