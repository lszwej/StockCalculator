using StockCalculator.Core.Validation;
using StockCalculator.Web.Forms;

namespace StockCalculator.Web.Localization;

public sealed partial record UiTexts
{
    public static UiTexts English { get; } = new()
    {
        PageTitle = "Stock profit and loss calculator",
        ChooseLanguage = "Choose language",
        SwitchToLightTheme = "Switch to light theme",
        SwitchToDarkTheme = "Switch to dark theme",

        ExchangeRatesHeading = "NBP average exchange rates",
        ExchangeRateFormat = "{0} zł (as of {1})",
        ExchangeRateMissing = "no rate available",

        Buy = "Buy",
        Sell = "Sell",
        Quantity = "Number of shares",
        PricePerShare = "Price per share",
        Currency = "Currency",
        CommissionPercent = "Commission %",
        Calculate = "Calculate",
        Clear = "Clear",

        StocksValue = "Value of shares",
        Commission = "Commission",
        BuyTotal = "Total cost",
        SellTotal = "Total value",

        Profit = "Profit",
        Loss = "Loss",
        GrossResult = "Gross result",
        CapitalGainsTax = "Capital gains tax",
        NetResult = "Net result",

        CalculationFailed = "The calculation failed. Check the values you entered.",
        ErrorTitle = "Error",
        RequestFailed = "An error occurred while processing your request.",
        RequestId = "Request ID",
        UnexpectedError = "An unexpected error occurred.",
        Reload = "Reload",
        Close = "Close",

        ValidationMessages = new Dictionary<(TradeField Field, string Key), string>
        {
            [(TradeField.Quantity, ValidationMessageKeys.Required)] = "Enter the number of shares.",
            [(TradeField.Quantity, ValidationMessageKeys.NotANumber)] = "Number of shares must be a number.",
            [(TradeField.Quantity, nameof(TradeRule.MustBePositive))] = "Number of shares must be greater than 0.",
            [(TradeField.Quantity, nameof(TradeRule.MustNotExceedMaximum))] = "Number of shares cannot exceed {0:N0}.",
            [(TradeField.Quantity, nameof(TradeRule.MustNotExceedBuyQuantity))] = "The number of shares sold cannot exceed the number bought.",
            [(TradeField.PricePerShare, ValidationMessageKeys.Required)] = "Enter the price per share.",
            [(TradeField.PricePerShare, ValidationMessageKeys.NotANumber)] = "Price per share must be a number.",
            [(TradeField.PricePerShare, nameof(TradeRule.MustBePositive))] = "Price per share must be greater than 0.",
            [(TradeField.PricePerShare, nameof(TradeRule.MustNotExceedMaximum))] = "Price per share cannot exceed {0:N0}.",
            [(TradeField.CommissionPercent, ValidationMessageKeys.Required)] = "Enter the commission.",
            [(TradeField.CommissionPercent, ValidationMessageKeys.NotANumber)] = "Commission % must be a number.",
            [(TradeField.CommissionPercent, nameof(TradeRule.MustNotBeNegative))] = "Commission cannot be negative.",
            [(TradeField.CommissionPercent, nameof(TradeRule.MustNotExceedMaximum))] = "Commission cannot exceed {0:N0}.",
            [(TradeField.Currency, nameof(TradeRule.MustBeSupportedCurrency))] = "The selected currency is not supported.",
            [(TradeField.Currency, nameof(TradeRule.MustMatchBuyCurrency))] = "The buy and sell currencies must be the same.",
        },
    };
}
