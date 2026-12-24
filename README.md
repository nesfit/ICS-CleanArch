# CookBook

Ukázková aplikace pro předměty ICS a IW5. Každá složka obsahuje celou aplikaci, kterou jde otevřít a spustit samostatně.

| Složka | Obsah | K čemu |
|---|---|---|
| `1-simple` | konzole a doména | začátek ICS, připravuje se |
| [`2-layered`](2-layered) | vrstvy, služby, EF Core, MAUI | povinný základ projektu ICS |
| [`3-clean`](3-clean) | navíc MediatR, CQRS, doménové události, outbox a Web API | nepovinné rozšíření v ICS |
| `4-web` | klienti MAUI a Blazor nad Web API | IW5, připravuje se |

## Co se liší mezi verzí 2 a 3

| | `2-layered` | `3-clean` |
|---|---|---|
| Id entit | `Guid` | vlastní typ pro každou entitu, například `RecipeId` |
| Aplikační vrstva | `RecipeService`, `IngredientService` | commands, queries a jejich handlery |
| Uložení změn | služba zavolá `SaveChangesAsync` | `UnitOfWorkBehavior` po úspěšném commandu |
| Reakce na změny | nejsou | doménové události a outbox |
| ViewModel volá | metodu služby | `IMediator` |

## Úpravy kódu

Soubor, který je v obou verzích, má být stejný. Výjimky jsou v `tools/different-files.txt`.

1. Společný soubor upravte ve složce `2-layered`.
2. `dotnet run tools/versions.cs -- sync` ho zkopíruje do `3-clean`.
3. `dotnet run tools/versions.cs` zkontroluje, že se verze liší jen tam, kde mají.
4. Spusťte testy obou verzí.

Kontrolu i testy spouští CI u každého pull requestu: na Linuxu vše kromě MAUI, na Windows sestavení a testy MAUI.
