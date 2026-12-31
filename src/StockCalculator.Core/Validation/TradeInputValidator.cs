using StockCalculator.Core.ExchangeRates;
using StockCalculator.Core.Models;

namespace StockCalculator.Core.Validation;

public enum TradeField
{
    Quantity,
    PricePerShare,
    CommissionPercent,
    Currency,
}

public enum TradeRule
{
    MustBePositive,
    MustNotBeNegative,
    MustNotExceedMaximum,
    MustBeSupportedCurrency,
    MustNotExceedBuyQuantity,
    MustMatchBuyCurrency,
}

public sealed record TradeValidationError(TradeField Field, TradeRule Rule);

public static class TradeLimits
{
    public const decimal MaxQuantity = 1_000_000_000_000m;
    public const decimal MaxPricePerShare = 1_000_000_000_000m;
    public const decimal MaxCommissionPercent = 100m;
}

public static class TradeInputValidator
{
    public static IReadOnlyList<TradeValidationError> Validate(TradeInput input)
    {
        ArgumentNullException.ThrowIfNull(input);

        return new[]
            {
                ValidateField(TradeField.Quantity, input.Quantity),
                ValidateField(TradeField.PricePerShare, input.PricePerShare),
                ValidateField(TradeField.CommissionPercent, input.CommissionPercent),
                ValidateCurrency(input.Currency),
            }
            .OfType<TradeValidationError>()
            .ToArray();
    }

    public static TradeValidationError? ValidateField(TradeField field, decimal value) => field switch
    {
        TradeField.Quantity => ValidatePositive(field, value, TradeLimits.MaxQuantity),
        TradeField.PricePerShare => ValidatePositive(field, value, TradeLimits.MaxPricePerShare),
        TradeField.CommissionPercent => ValidateNonNegative(field, value, TradeLimits.MaxCommissionPercent),
        _ => throw new ArgumentOutOfRangeException(nameof(field), field, "Unsupported trade field."),
    };

    public static TradeValidationError? ValidateCurrency(string currency) =>
        TradeCurrencies.All.Contains(currency)
            ? null
            : new TradeValidationError(TradeField.Currency, TradeRule.MustBeSupportedCurrency);

    public static TradeValidationError? ValidateSellQuantity(decimal buyQuantity, decimal sellQuantity) =>
        sellQuantity > buyQuantity
            ? new TradeValidationError(TradeField.Quantity, TradeRule.MustNotExceedBuyQuantity)
            : null;

    public static TradeValidationError? ValidateSellCurrency(string buyCurrency, string sellCurrency) =>
        sellCurrency != buyCurrency
            ? new TradeValidationError(TradeField.Currency, TradeRule.MustMatchBuyCurrency)
            : null;

    private static TradeValidationError? ValidatePositive(TradeField field, decimal value, decimal maxValue) =>
        value > 0m
            ? ValidateMaximum(field, value, maxValue)
            : new TradeValidationError(field, TradeRule.MustBePositive);

    private static TradeValidationError? ValidateNonNegative(TradeField field, decimal value, decimal maxValue) =>
        value >= 0m
            ? ValidateMaximum(field, value, maxValue)
            : new TradeValidationError(field, TradeRule.MustNotBeNegative);

    private static TradeValidationError? ValidateMaximum(TradeField field, decimal value, decimal maxValue) =>
        value > maxValue
            ? new TradeValidationError(field, TradeRule.MustNotExceedMaximum)
            : null;
}
