using System.Globalization;

namespace CookBook.Presentation.MauiApplication.Services.Interfaces;

public interface ILocalizationService
{
    string[] GetSupportedCultures();
    void SetCulture(CultureInfo culture);
}
