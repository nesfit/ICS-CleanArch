# CookBook

Sample application for the ICS and IW5 courses. Each folder contains a complete application that can be opened and run on its own.

| Folder | Content | Purpose |
|---|---|---|
| [`1-simple`](1-simple) | console and domain, data in memory | start of ICS |
| [`2-clean-services`](2-clean-services) | Clean Architecture with ordinary services, EF Core, MAUI | mandatory base of the ICS project |
| [`3-clean`](3-clean) | adds MediatR, CQRS, Gridify, AutoMapper, domain events, outbox and Web API | optional extension in ICS |
| `4-web` | MAUI and Blazor clients on top of the Web API, modules and permissions | IW5, not ready yet |

## Differences between versions 1 and 2

| | `1-simple` | `2-clean-services` |
|---|---|---|
| Broken rule | `CookBookException` is thrown | `Result` with an error is returned |
| Rules for a name or an amount | checked in the entity constructor | value object, for example `RecipeName` |
| Data | list in memory (`RecipeBook`) | database accessed by EF Core and repositories |
| Link from a recipe to an ingredient | object reference | `IngredientId` |
| User interface | console | MAUI |

To run version 1, use `dotnet run --project src/CookBook.ConsoleApp` in the `1-simple` folder.

## Differences between versions 2 and 3

| | `2-clean-services` | `3-clean` |
|---|---|---|
| Entity ids | `Guid` | separate type for each entity, for example `RecipeId` |
| Application layer | `RecipeService`, `IngredientService` | commands, queries and their handlers |
| Saving changes | the service calls `SaveChangesAsync` | `UnitOfWorkBehavior` after a successful command |
| Filter, sorting and paging | LINQ written by hand | Gridify, the fields are listed in `GridifyMapper` |
| Response from an entity | `Select` written by hand | AutoMapper, the differences are listed in `MappingProfile` |
| Reactions to changes | none | domain events and outbox |
| View models call | a service method | `IMediator` |

In version 3, a client of the Web API sends the filter as a text:

```
GET /recipe?filter=name=*soup/i,duration<=00:30:00&orderBy=duration desc&page=1&pageSize=10
```

`=*` means contains, `/i` ignores case and a comma means "and". The complete syntax is in the [Gridify documentation](https://alirezanet.github.io/Gridify/guide/filtering). An unknown field or a wrong value ends with 400.

## Changing the code

Version 1 is independent. A file that exists in both versions 2 and 3 should be identical. Exceptions are listed in `tools/different-files.txt`.

1. Change the shared file in `2-clean-services`.
2. Run `dotnet run tools/versions.cs -- sync` to copy it to `3-clean`.
3. Run `dotnet run tools/versions.cs` to check that the versions differ only where they should.
4. Run the tests of all affected versions.

CI runs the check and the tests for every pull request: everything except MAUI on Linux, the MAUI build and tests on Windows.

Code, comments and documentation in this repository are written in English.

## License

[GNU General Public License v3.0](LICENSE), the same as the [ICS course repository](https://github.com/nesfit/ICS).

MediatR and AutoMapper, used in version 3, are no longer released under the MIT license, but under the [Reciprocal Public License 1.5 or a commercial license](https://luckypennysoftware.com/license). Check it before you use them in your own product.
