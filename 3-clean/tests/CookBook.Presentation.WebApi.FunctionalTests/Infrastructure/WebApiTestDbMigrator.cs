using CookBook.Application.ExternalInterfaces;
using CookBook.Infrastructure;

namespace CookBook.Presentation.WebApi.FunctionalTests.Infrastructure;

internal sealed class WebApiTestDbMigrator(CookBookDbContext dbContext) : IDbMigrator
{
    public void Migrate()
    {
        dbContext.Database.EnsureCreated();
    }
}
