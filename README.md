# CookBook

Ukázková aplikace pro předměty ICS a IW5. Každá složka obsahuje celou aplikaci, kterou jde otevřít a spustit samostatně.

| Složka | Obsah | K čemu |
|---|---|---|
| [`1-simple`](1-simple) | konzole a doména, data v paměti | začátek ICS |
| [`2-layered`](2-layered) | vrstvy, služby, EF Core, MAUI | povinný základ projektu ICS |
| [`3-clean`](3-clean) | navíc MediatR, CQRS, doménové události, outbox a Web API | nepovinné rozšíření v ICS |
| `4-web` | klienti MAUI a Blazor nad Web API | IW5, připravuje se |

## Co se liší mezi verzí 1 a 2

| | `1-simple` | `2-layered` |
|---|---|---|
| Porušené pravidlo | výjimka `CookBookException` | návratová hodnota `Result` s chybou |
| Pravidla pro název nebo množství | kontrola v konstruktoru entity | value object, například `RecipeName` |
| Data | seznam v paměti (`RecipeBook`) | databáze přes EF Core a repozitáře |
| Vazba receptu na ingredienci | odkaz na objekt | `IngredientId` |
| Ovládání | konzole | MAUI |

Verzi 1 spustíte příkazem `dotnet run --project src/CookBook.ConsoleApp` ve složce `1-simple`.

## Co se liší mezi verzí 2 a 3

| | `2-layered` | `3-clean` |
|---|---|---|
| Id entit | `Guid` | vlastní typ pro každou entitu, například `RecipeId` |
| Aplikační vrstva | `RecipeService`, `IngredientService` | commands, queries a jejich handlery |
| Uložení změn | služba zavolá `SaveChangesAsync` | `UnitOfWorkBehavior` po úspěšném commandu |
| Reakce na změny | nejsou | doménové události a outbox |
| ViewModel volá | metodu služby | `IMediator` |

## Úpravy kódu

Verze 1 je samostatná. Soubor, který je ve verzích 2 i 3, má být stejný. Výjimky jsou v `tools/different-files.txt`.

1. Společný soubor upravte ve složce `2-layered`.
2. `dotnet run tools/versions.cs -- sync` ho zkopíruje do `3-clean`.
3. `dotnet run tools/versions.cs` zkontroluje, že se verze liší jen tam, kde mají.
4. Spusťte testy všech dotčených verzí.

Kontrolu i testy spouští CI u každého pull requestu: na Linuxu vše kromě MAUI, na Windows sestavení a testy MAUI.
