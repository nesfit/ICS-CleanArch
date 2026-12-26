using ArchUnitNET.Domain;
using ArchUnitNET.Loader;
using ArchUnitNET.xUnit;
using CookBook.Domain.Recipes;
using static ArchUnitNET.Fluent.ArchRuleDefinition;
using Assembly = System.Reflection.Assembly;

namespace CookBook.ArchitectureTests;

/// <summary>
/// The rules of Clean Architecture written as tests: dependencies point only to the domain,
/// and the technologies used by the infrastructure do not get to the inner layers.
/// </summary>
public class LayerDependencyTests
{
    private static readonly Assembly DomainAssembly = typeof(Recipe).Assembly;
    private static readonly Assembly ApplicationAssembly = typeof(Application.Installer).Assembly;
    private static readonly Assembly InfrastructureAssembly = typeof(Infrastructure.Installer).Assembly;

    private static readonly Architecture Architecture = new ArchLoader()
        .LoadAssemblies(DomainAssembly, ApplicationAssembly, InfrastructureAssembly)
        .Build();

    [Fact]
    public void Domain_DoesNotDependOnOtherLayers()
        => Types().That().ResideInAssembly(DomainAssembly)
            .Should().NotDependOnAny(Types().That().ResideInAssembly(ApplicationAssembly, InfrastructureAssembly))
            .Check(Architecture);

    [Fact]
    public void Application_DoesNotDependOnInfrastructure()
        => Types().That().ResideInAssembly(ApplicationAssembly)
            .Should().NotDependOnAny(Types().That().ResideInAssembly(InfrastructureAssembly))
            .Check(Architecture);

    [Fact]
    public void Domain_UsesOnlyDotNetItself()
        => Assert.All(GetUsedLibraries(DomainAssembly), library => Assert.StartsWith("System.", library));

    /// <summary>
    /// The application layer uses the general part of EF Core for its queries.
    /// It must not know which database is behind it, so the library for SQLite and the common base
    /// of relational databases belong to the infrastructure.
    /// </summary>
    [Fact]
    public void Application_DoesNotKnowTheDatabase()
    {
        string[] forbidden = ["Microsoft.EntityFrameworkCore.Relational", "Microsoft.EntityFrameworkCore.Sqlite", "Microsoft.Data.Sqlite"];

        Assert.Empty(GetUsedLibraries(ApplicationAssembly).Intersect(forbidden));
    }

    [Fact]
    public void RepositoryInterfaces_AreInApplication()
        => Interfaces().That().HaveNameEndingWith("Repository")
            .Should().ResideInAssembly(ApplicationAssembly)
            .Check(Architecture);

    [Fact]
    public void RepositoryImplementations_AreInInfrastructure()
        => Classes().That().HaveNameEndingWith("Repository")
            .Should().ResideInAssembly(InfrastructureAssembly)
            .Check(Architecture);

    // Contains only the libraries which the code really uses, not every package installed in the project.
    private static IEnumerable<string> GetUsedLibraries(Assembly assembly)
        => assembly.GetReferencedAssemblies().Select(reference => reference.Name!);
}
