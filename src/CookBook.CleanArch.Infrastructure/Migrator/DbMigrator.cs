using CookBook.CleanArch.Application.ExternalInterfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Options;

namespace CookBook.CleanArch.Infrastructure.Migrator;

public class DbMigrator(IDbContextFactory<CookBookDbContext> dbContextFactory, IOptions<DbOptions> options)
    : IDbMigrator
{
    public void Migrate()
    {
        using CookBookDbContext dbContext = dbContextFactory.CreateDbContext();

        if(options.Value.RecreateDatabaseEachTime)
        {
            dbContext.Database.EnsureDeleted();
        }

        if (WasCreatedWithoutMigrations(dbContext))
        {
            throw new InvalidOperationException(
                "The database has no migration history, so it can not be updated. Back up the data you need, then " +
                $"delete the file or set {nameof(DbOptions.RecreateDatabaseEachTime)} to true for one run. " +
                $"Database: {options.Value.DatabaseFilePath}");
        }

        dbContext.Database.Migrate();
    }

    // Databases created by EnsureCreated() have tables, but no record of applied migrations.
    private static bool WasCreatedWithoutMigrations(CookBookDbContext dbContext)
    {
        var creator = dbContext.GetService<IRelationalDatabaseCreator>();
        return creator.Exists() && creator.HasTables() && !dbContext.Database.GetAppliedMigrations().Any();
    }
}
