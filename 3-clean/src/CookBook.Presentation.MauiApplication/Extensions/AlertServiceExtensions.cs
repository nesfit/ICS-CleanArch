using CookBook.Domain;
using CookBook.Presentation.MauiApplication.Resources.Texts;
using CookBook.Presentation.MauiApplication.Services.Interfaces;

namespace CookBook.Presentation.MauiApplication.Extensions;

public static class AlertServiceExtensions
{
    public static Task DisplayErrorAsync(this IAlertService alertService, Error error)
        => alertService.DisplayAsync(ControlTexts.Error_Alert_Title, error.ToLocalizedMessage());
}
