using CookBook.Common.Tests;
using CookBook.Domain.Recipes;
using CookBook.Domain.Recipes.Enums;
using CookBook.Domain.Recipes.ValueObjects;
using CookBook.Infrastructure;
using CookBook.Infrastructure.Factories;
using CookBook.Infrastructure.Migrator;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Options;

namespace CookBook.Application.IntegrationTests;

public sealed class DbMigratorTests : IDisposable
{
    private readonly DbOptions _dbOptions = new()
    {
        DatabaseDirectory = Path.GetTempPath(),
        DatabaseName = $"{nameof(DbMigratorTests)}_{Guid.NewGuid():N}.db"
    };

    private readonly DbContextSqLiteFactory _dbContextFactory;

    public DbMigratorTests()
    {
        _dbContextFactory = new DbContextSqLiteFactory(_dbOptions.DatabaseFilePath);
    }

    [Fact]
    public void Migrations_MatchCurrentModel()
    {
        using var db = _dbContextFactory.CreateDbContext();

        Assert.False(db.Database.HasPendingModelChanges());
    }

    [Fact]
    public void Migrate_WithNewDatabase_AppliesAllMigrations()
    {
        CreateMigrator().Migrate();

        using var db = _dbContextFactory.CreateDbContext();
        Assert.NotEmpty(db.Database.GetAppliedMigrations());
        Assert.Empty(db.Database.GetPendingMigrations());
    }

    [Fact]
    public void Migrate_WithDatabaseWithoutMigrationHistory_ThrowsAndPreservesData()
    {
        var ingredients = IngredientTestData.CreateSet().All;
        using (var db = _dbContextFactory.CreateDbContext())
        {
            db.Database.EnsureCreated();
            db.AddRange(ingredients);
            db.SaveChanges();
        }

        var exception = Assert.Throws<InvalidOperationException>(() => CreateMigrator().Migrate());

        Assert.Contains(nameof(DbOptions.RecreateDatabaseEachTime), exception.Message);
        using var unchanged = _dbContextFactory.CreateDbContext();
        Assert.Equal(ingredients.Count, unchanged.Ingredients.Count());
    }

    public void Dispose()
    {
        using var db = _dbContextFactory.CreateDbContext();
        db.Database.EnsureDeleted();
    }

    private DbMigrator CreateMigrator() => new(_dbContextFactory, Options.Create(_dbOptions));

    private static Recipe LoadRecipe(CookBookDbContext db, Recipe recipe)
        => db.Recipes.Include(r => r.Ingredients).Include(r => r.Reviews).Single(r => r.Id == recipe.Id);
}
