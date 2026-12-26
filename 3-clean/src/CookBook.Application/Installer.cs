using CookBook.Application.Behaviors;
using Gridify;
using Microsoft.Extensions.DependencyInjection;

namespace CookBook.Application;

public static class Installer
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddMediatR(options =>
        {
            options.RegisterServicesFromAssembly(typeof(Installer).Assembly);
            options.AddOpenBehavior(typeof(UnitOfWorkBehavior<,>));
        });
        services.AddAutoMapper(_ => { }, typeof(Installer).Assembly);

        GridifyGlobalConfiguration.DefaultPageSize = 10;
        // Values from the filter are sent to the database as parameters, not as a part of the SQL text.
        GridifyGlobalConfiguration.EnableEntityFrameworkCompatibilityLayer();

        return services;
    }
}
