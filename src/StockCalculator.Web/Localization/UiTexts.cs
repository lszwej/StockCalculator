using StockCalculator.Core.Validation;

namespace StockCalculator.Web.Localization;

public sealed partial record UiTexts
{
    public required string PageTitle { get; init; }
    public required string ChooseLanguage { get; init; }
    public required string SwitchToLightTheme { get; init; }
    public required string SwitchToDarkTheme { get; init; }

    public required string ExchangeRatesHeading { get; init; }
    public required string ExchangeRateFormat { get; init; }
    public required string ExchangeRateMissing { get; init; }

    public required string Buy { get; init; }
    public required string Sell { get; init; }
    public required string Quantity { get; init; }
    public required string PricePerShare { get; init; }
    public required string Currency { get; init; }
    public required string CommissionPercent { get; init; }
    public required string Calculate { get; init; }
    public required string Clear { get; init; }

    public required string StocksValue { get; init; }
    public required string Commission { get; init; }
    public required string BuyTotal { get; init; }
    public required string SellTotal { get; init; }

    public required string Profit { get; init; }
    public required string Loss { get; init; }
    public required string GrossResult { get; init; }
    public required string CapitalGainsTax { get; init; }
    public required string NetResult { get; init; }

    public required string CalculationFailed { get; init; }
    public required string ErrorTitle { get; init; }
    public required string RequestFailed { get; init; }
    public required string RequestId { get; init; }
    public required string UnexpectedError { get; init; }
    public required string Reload { get; init; }
    public required string Close { get; init; }

    public required IReadOnlyDictionary<(TradeField Field, string Key), string> ValidationMessages { get; init; }
}
