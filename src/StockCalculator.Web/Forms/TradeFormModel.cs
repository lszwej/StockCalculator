using System.ComponentModel.DataAnnotations;
using StockCalculator.Core.ExchangeRates;
using StockCalculator.Core.Models;
using StockCalculator.Core.Validation;

namespace StockCalculator.Web.Forms;

public sealed class TradeFormModel
{
    [Required(ErrorMessage = ValidationMessageKeys.Required)]
    [TradeFieldRule(TradeField.Quantity)]
    public decimal? Quantity { get; set; }

    [Required(ErrorMessage = ValidationMessageKeys.Required)]
    [TradeFieldRule(TradeField.PricePerShare)]
    public decimal? PricePerShare { get; set; }

    public string Currency { get; set; } = TradeCurrencies.Pln;

    [Required(ErrorMessage = ValidationMessageKeys.Required)]
    [TradeFieldRule(TradeField.CommissionPercent)]
    public decimal? CommissionPercent { get; set; } = 0m;

    public TradeInput ToTradeInput() => new(
        Quantity ?? throw MissingValue(nameof(Quantity)),
        PricePerShare ?? throw MissingValue(nameof(PricePerShare)),
        CommissionPercent ?? throw MissingValue(nameof(CommissionPercent)),
        Currency);

    private static InvalidOperationException MissingValue(string propertyName) =>
        new($"{propertyName} must be provided before conversion to {nameof(TradeInput)}.");
}
