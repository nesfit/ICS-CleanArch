using CookBook.CleanArch.Common.Tests;
using CookBook.CleanArch.Domain.Recipes;
using CookBook.CleanArch.Domain.Recipes.Enums;
using CookBook.CleanArch.Domain.Recipes.ValueObjects;
using CookBook.CleanArch.Infrastructure;
using CookBook.CleanArch.Infrastructure.Factories;
using CookBook.CleanArch.Infrastructure.Migrator;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Options;

namespace CookBook.CleanArch.Application.IntegrationTests;

public sealed class DbMigratorTests : IDisposable
{
    private const string LastMigrationBeforeReviews = "20260414105334_AddedMissingFKToConfiguration";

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
        Assert.Contains(LastMigrationBeforeReviews, db.Database.GetAppliedMigrations());
        Assert.Empty(db.Database.GetPendingMigrations());
    }

    [Fact]
    public void Migrate_WithDatabaseCreatedBeforeReviews_AddsReviewsAndPreservesData()
    {
        var ingredient = IngredientTestData.CreateIngredient();
        var recipe = RecipeTestData.CreateRecipe(ingredients:
        [
            new RecipeIngredientData(ingredient.Id, IngredientAmount.CreateObject(1).Value, MeasurementUnit.Pieces)
        ]);
        using (var db = _dbContextFactory.CreateDbContext())
        {
            db.GetService<IMigrator>().Migrate(LastMigrationBeforeReviews);
            db.Add(ingredient);
            db.Add(recipe);
            db.SaveChanges();
        }

        CreateMigrator().Migrate();

        using (var db = _dbContextFactory.CreateDbContext())
        {
            var migrated = LoadRecipe(db, recipe);
            Assert.Equal(recipe.Name, migrated.Name);
            Assert.Single(migrated.Ingredients);
            Assert.True(migrated.AddReview(5, "Great").IsSuccess);
            db.SaveChanges();
        }

        using (var db = _dbContextFactory.CreateDbContext())
        {
            Assert.Single(LoadRecipe(db, recipe).Reviews);
        }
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
