using ArchUnitNET.Domain;
using ArchUnitNET.Loader;
using CookBook.Domain.Shared;
using Assembly = System.Reflection.Assembly;

namespace CookBook.ArchitectureTests;

public class ArchitectureTestBase
{
    protected const string CoreNamespace = "CookBook.Domain";
    protected const string ApplicationNamespace = "CookBook.Application";
    protected const string InfrastructureNamespace = "CookBook.Infrastructure";
    protected const string MauiNamespace = "CookBook.Ui";
    protected const string WebApiNamespace = "CookBook.WebApi";
    
    protected static readonly Assembly DomainAssembly = typeof(AggregateRootBase<>).Assembly;
    protected static readonly Assembly ApplicationAssembly = typeof(Application.Installer).Assembly;
    protected static readonly Assembly InfrastructureAssembly = typeof(Infrastructure.Installer).Assembly;
    protected static readonly Assembly WebApiAssembly = typeof(Program).Assembly;

    protected static readonly Architecture Architecture = new ArchLoader()
        .LoadAssemblies(
            DomainAssembly,
            ApplicationAssembly,
            InfrastructureAssembly,
            WebApiAssembly)
        .Build();
}
