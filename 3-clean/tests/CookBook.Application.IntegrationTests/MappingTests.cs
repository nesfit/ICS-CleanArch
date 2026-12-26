using AutoMapper;
using CookBook.Application.IntegrationTests.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace CookBook.Application.IntegrationTests;

public class MappingTests
{
    /// <summary>
    /// Finds a property of a response without a source, for example after a property of an entity is renamed.
    /// </summary>
    [Fact]
    public async Task Mapping_IsComplete()
    {
        await using var testHost = await SqliteApplicationTestHost.CreateAsync();

        testHost.Services.GetRequiredService<IMapper>().ConfigurationProvider.AssertConfigurationIsValid();
    }
}
