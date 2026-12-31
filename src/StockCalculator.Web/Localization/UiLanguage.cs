using System.Globalization;
using StockCalculator.Core.Validation;
using StockCalculator.Web.Formatting;

namespace StockCalculator.Web.Localization;

public sealed class UiLanguage
{
    public static UiLanguage Polish { get; } = new("pl", "pl-PL", "Polski", "img/flag-pl.svg", UiTexts.Polish);

    public static UiLanguage English { get; } = new("en", "en-GB", "English", "img/flag-gb.svg", UiTexts.English);

    public static UiLanguage Default => Polish;

    public static IReadOnlyList<UiLanguage> All { get; } = [Polish, English];

    private UiLanguage(string code, string cultureName, string nativeName, string flagPath, UiTexts texts)
    {
        Code = code;
        Culture = CultureInfo.GetCultureInfo(cultureName);
        NativeName = nativeName;
        FlagPath = flagPath;
        Texts = texts;
        Format = new NumberFormatter(Culture);
    }

    public string Code { get; }

    public CultureInfo Culture { get; }

    public string NativeName { get; }

    public string FlagPath { get; }

    public UiTexts Texts { get; }

    public NumberFormatter Format { get; }

    public static UiLanguage FromCulture(CultureInfo culture) =>
        All.FirstOrDefault(language => language.Culture.Name == culture.Name) ?? Default;

    public string ValidationMessage(TradeField field, string key) =>
        Texts.ValidationMessages.TryGetValue((field, key), out var message)
            ? string.Format(Culture, message, MaximumOf(field))
            : key;

    private static decimal? MaximumOf(TradeField field) => field switch
    {
        TradeField.Quantity => TradeLimits.MaxQuantity,
        TradeField.PricePerShare => TradeLimits.MaxPricePerShare,
        TradeField.CommissionPercent => TradeLimits.MaxCommissionPercent,
        _ => null,
    };
}
