using System.Globalization;
using StockCalculator.Core.ExchangeRates;

namespace StockCalculator.Web.Formatting;

public sealed class NumberFormatter(CultureInfo culture)
{
    private const char NonBreakingSpace = '\u00A0';
    private const string ZlotySymbol = "zł";

    public string Money(decimal value, string currency) =>
        $"{value.ToString("N2", culture)}{NonBreakingSpace}{(currency == TradeCurrencies.Pln ? ZlotySymbol : currency)}";

    public string ExchangeRate(decimal value) => value.ToString("N4", culture);

    public string Date(DateOnly value) => value.ToString("d", culture);
}
