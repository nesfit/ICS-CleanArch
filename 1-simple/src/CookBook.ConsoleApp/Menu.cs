using CookBook.Domain;

namespace CookBook.ConsoleApp;

/// <summary>
/// Reads commands from the console and prints the results. It contains no business rules, those are in the domain.
/// </summary>
internal class Menu(RecipeBook recipeBook)
{
    public void Run()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("1 - all recipes, 2 - find by name, 3 - recipe detail, 4 - add recipe, 0 - end");

            var choice = Read("Choice");

            try
            {
                switch (choice)
                {
                    case "1":
                        PrintList(recipeBook.GetAll());
                        break;
                    case "2":
                        PrintList(recipeBook.FindByName(Read("Name contains") ?? ""));
                        break;
                    case "3":
                        PrintDetail();
                        break;
                    case "4":
                        AddRecipe();
                        break;
                    case "0" or null:
                        return;
                    default:
                        Console.WriteLine("Unknown choice.");
                        break;
                }
            }
            catch (CookBookException exception)
            {
                // Only broken business rules are expected here. Other exceptions are errors in the code.
                Console.WriteLine($"Error: {exception.Message}");
            }
        }
    }

    private static void PrintList(IReadOnlyList<Recipe> recipes)
    {
        if (recipes.Count == 0)
            Console.WriteLine("No recipes found.");

        for (var i = 0; i < recipes.Count; i++)
            Console.WriteLine($"{i + 1}. {recipes[i].Name} ({recipes[i].Type}, {recipes[i].Duration.TotalMinutes} min)");
    }

    private void PrintDetail()
    {
        var recipes = recipeBook.GetAll();
        PrintList(recipes);

        if (!int.TryParse(Read("Recipe number"), out var number) || number < 1 || number > recipes.Count)
        {
            Console.WriteLine("There is no such recipe.");
            return;
        }

        var recipe = recipes[number - 1];
        Console.WriteLine($"{recipe.Name} ({recipe.Type}, {recipe.Duration.TotalMinutes} min)");

        foreach (var item in recipe.Ingredients)
            Console.WriteLine($"- {item.Ingredient.Name}: {item.Amount} {item.Unit}");
    }

    private void AddRecipe()
    {
        var name = Read("Name") ?? "";
        var type = ReadEnum<RecipeType>("Type");
        var minutes = ReadNumber("Duration in minutes");

        var ingredients = new List<RecipeIngredient>();
        while (Read("Ingredient name (empty to finish)") is { Length: > 0 } ingredientName)
        {
            var amount = ReadNumber("Amount");
            var unit = ReadEnum<MeasurementUnit>("Unit");
            ingredients.Add(new RecipeIngredient(new Ingredient(ingredientName), amount, unit));
        }

        recipeBook.Add(new Recipe(name, type, TimeSpan.FromMinutes((double)minutes), ingredients));
        Console.WriteLine("Recipe added.");
    }

    private static string? Read(string label)
    {
        Console.Write($"{label}: ");
        return Console.ReadLine()?.Trim();
    }

    private static decimal ReadNumber(string label)
        => decimal.TryParse(Read(label), out var number)
            ? number
            : throw new CookBookException($"{label} must be a number.");

    // Generic method, it works for any enum.
    private static TEnum ReadEnum<TEnum>(string label) where TEnum : struct, Enum
    {
        var options = string.Join(", ", Enum.GetNames<TEnum>());

        return Enum.TryParse<TEnum>(Read($"{label} ({options})"), ignoreCase: true, out var value) && Enum.IsDefined(value)
            ? value
            : throw new CookBookException($"{label} must be one of: {options}.");
    }
}
