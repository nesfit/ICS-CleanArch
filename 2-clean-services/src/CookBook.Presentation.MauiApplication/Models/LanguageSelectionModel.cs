using System.Globalization;
using CookBook.Presentation.MauiApplication.Resources.Texts;

namespace CookBook.Presentation.MauiApplication.Models;

public class LanguageSelectionModel
{
    public required string Culture { get; set; }
    public string Text => LanguageTexts.ResourceManager.GetString(Culture, CultureInfo.CurrentUICulture)!;
}
