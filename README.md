# CookBook

Sample application for the ICS and IW5 courses. Each folder contains a complete application that can be opened and run on its own.

| Folder | Content | Purpose |
|---|---|---|
| [`1-simple`](1-simple) | console and domain, data in memory | start of ICS |
| [`2-clean-services`](2-clean-services) | Clean Architecture with ordinary services, EF Core, MAUI | mandatory base of the ICS project |
| [`3-clean`](3-clean) | adds MediatR, CQRS, domain events, outbox and Web API | optional extension in ICS |
| `4-web` | MAUI and Blazor clients on top of the Web API | IW5, not ready yet |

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
| Reactions to changes | none | domain events and outbox |
| View models call | a service method | `IMediator` |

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
