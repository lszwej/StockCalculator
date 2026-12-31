using System.Globalization;
using Microsoft.AspNetCore.Components;

namespace StockCalculator.Web.Localization;

/// <summary>Language of a single request or Blazor circuit, cascaded to all components.</summary>
public sealed class LanguageSelector
{
    private UiLanguage current = UiLanguage.FromCulture(CultureInfo.CurrentUICulture);

    public LanguageSelector() => Source = new CascadingValueSource<UiLanguage>(() => current, isFixed: false);

    public CascadingValueSource<UiLanguage> Source { get; }

    public Task SelectAsync(UiLanguage language)
    {
        ArgumentNullException.ThrowIfNull(language);

        if (language == current)
        {
            return Task.CompletedTask;
        }

        current = language;
        return Source.NotifyChangedAsync(language);
    }
}
