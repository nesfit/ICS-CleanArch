#:property TargetFramework=net11.0-windows
#:property UseWindowsForms=true
#:property EnableWindowsTargeting=true
#:property PublishAot=false
#:package FlaUI.UIA3@5.0.0

// Starts the MAUI application, goes through its screens like a user and saves a picture of each of them.
// It works only on Windows, see .github/workflows/screenshots.yml.
//
//   dotnet run tools/screenshots.cs -- <path to the exe> <output folder>

using FlaUI.Core.AutomationElements;
using FlaUI.Core.Capturing;
using FlaUI.Core.Definitions;
using FlaUI.Core.Input;
using FlaUI.Core.Tools;
using FlaUI.UIA3;
using Application = FlaUI.Core.Application;

if (args is not [var exe, var output])
{
    Console.Error.WriteLine("Usage: dotnet run tools/screenshots.cs -- <path to the exe> <output folder>");
    return 2;
}

// Letter that the icon font draws as a pencil, see Resources/Fonts/IconKeys.cs of the application.
const string editIcon = "f";

Directory.CreateDirectory(output);

using var automation = new UIA3Automation();
using var app = Application.Launch(exe);
Window? window = null;

try
{
    window = app.GetMainWindow(automation, TimeSpan.FromSeconds(90))
        ?? throw new InvalidOperationException("The application did not open a window.");
    window.Patterns.Transform.PatternOrDefault?.Move(0, 0);
    window.Patterns.Transform.PatternOrDefault?.Resize(1600, 900);
    window.SetForeground();

    Find("Add Recipe");
    Save("recipe-list");

    Click("File");
    Click("Ingredients");
    Find("Add ingredient");
    Save("ingredient-list");

    Click("Apple Juice");
    Find(editIcon);
    Save("ingredient-detail");

    Click(editIcon);
    Find("Save");
    Save("ingredient-edit");

    // The arrow in the title, first to the detail and then to the list.
    Click("Back");
    Find(editIcon);
    Click("Back");
    Click("Add ingredient");
    // The name is empty, so the form shows an error and Save is disabled.
    Find("Save");
    Save("ingredient-create");

    return 0;
}
catch (Exception exception)
{
    Console.Error.WriteLine(exception);
    using (var screen = Capture.Screen())
        screen.ToFile(Path.Combine(output, "error.png"));
    if (window is not null)
        PrintTree(window, 0);
    return 1;
}
finally
{
    if (!app.HasExited)
        app.Kill();
}

AutomationElement Find(string name)
{
    var element = Retry.WhileNull(
        () => app.GetAllTopLevelWindows(automation)
            .SelectMany(top => top.FindAllDescendants(x => x.ByName(name)))
            .FirstOrDefault(x => !x.IsOffscreen),
        timeout: TimeSpan.FromSeconds(20)).Result;

    return element ?? throw new InvalidOperationException($"'{name}' is not on the screen.");
}

void Click(string name)
{
    var element = Find(name);
    Thread.Sleep(TimeSpan.FromSeconds(1)); // a menu or a page may still be opening

    // Buttons and menu items can be pressed without the mouse. A click of the mouse was sometimes lost on the CI machine.
    if (element.Patterns.Invoke.TryGetPattern(out var invoke))
    {
        invoke.Invoke();
        return;
    }

    var bounds = element.BoundingRectangle;
    Mouse.Click(new System.Drawing.Point(bounds.X + bounds.Width / 2, bounds.Y + bounds.Height / 2));
}

void Save(string name)
{
    // Pictures are downloaded from the internet and the screen change is animated.
    Thread.Sleep(TimeSpan.FromSeconds(4));

    if (app.HasExited)
        throw new InvalidOperationException($"The application ended before the picture '{name}'.");

    using var image = Capture.Element(window!);
    image.ToFile(Path.Combine(output, $"{name}.png"));
    Console.WriteLine($"{name}: {image.Bitmap.Width}×{image.Bitmap.Height}");
}

static void PrintTree(AutomationElement element, int level)
{
    Console.Error.WriteLine($"{new string(' ', level * 2)}{element.Properties.ControlType.ValueOrDefault} '{element.Properties.Name.ValueOrDefault}' {element.Properties.BoundingRectangle.ValueOrDefault}");
    foreach (var child in element.FindAllChildren())
        PrintTree(child, level + 1);
}
