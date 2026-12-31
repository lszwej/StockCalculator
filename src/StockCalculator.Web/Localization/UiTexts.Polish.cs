using StockCalculator.Core.Validation;
using StockCalculator.Web.Forms;

namespace StockCalculator.Web.Localization;

public sealed partial record UiTexts
{
    public static UiTexts Polish { get; } = new()
    {
        PageTitle = "Kalkulator zysku i straty z akcji",
        ChooseLanguage = "Wybierz język",
        SwitchToLightTheme = "Przełącz na jasny motyw",
        SwitchToDarkTheme = "Przełącz na ciemny motyw",

        ExchangeRatesHeading = "Średnie kursy NBP",
        ExchangeRateFormat = "{0} zł (z dnia {1})",
        ExchangeRateMissing = "brak kursu",

        Buy = "Kupno",
        Sell = "Sprzedaż",
        Quantity = "Ilość akcji",
        PricePerShare = "Cena za akcję",
        Currency = "Waluta",
        CommissionPercent = "Prowizja %",
        Calculate = "Przelicz",
        Clear = "Wyczyść",

        StocksValue = "Wartość akcji",
        Commission = "Prowizja",
        BuyTotal = "Koszt całkowity",
        SellTotal = "Wartość całkowita",

        Profit = "Zysk",
        Loss = "Strata",
        GrossResult = "Wynik brutto",
        CapitalGainsTax = "Podatek Belki",
        NetResult = "Wynik netto",

        CalculationFailed = "Nie udało się przeliczyć wartości. Sprawdź wprowadzone dane.",
        ErrorTitle = "Błąd",
        RequestFailed = "Wystąpił błąd podczas przetwarzania żądania.",
        RequestId = "Identyfikator żądania",
        UnexpectedError = "Wystąpił nieoczekiwany błąd.",
        Reload = "Odśwież",
        Close = "Zamknij",

        ValidationMessages = new Dictionary<(TradeField Field, string Key), string>
        {
            [(TradeField.Quantity, ValidationMessageKeys.Required)] = "Podaj ilość akcji.",
            [(TradeField.Quantity, ValidationMessageKeys.NotANumber)] = "Pole Ilość akcji musi być liczbą.",
            [(TradeField.Quantity, nameof(TradeRule.MustBePositive))] = "Ilość akcji musi być większa od 0.",
            [(TradeField.Quantity, nameof(TradeRule.MustNotExceedMaximum))] = "Ilość akcji nie może przekraczać {0:N0}.",
            [(TradeField.Quantity, nameof(TradeRule.MustNotExceedBuyQuantity))] = "Ilość akcji przy sprzedaży nie może przekraczać ilości przy kupnie.",
            [(TradeField.PricePerShare, ValidationMessageKeys.Required)] = "Podaj cenę za akcję.",
            [(TradeField.PricePerShare, ValidationMessageKeys.NotANumber)] = "Pole Cena za akcję musi być liczbą.",
            [(TradeField.PricePerShare, nameof(TradeRule.MustBePositive))] = "Cena za akcję musi być większa od 0.",
            [(TradeField.PricePerShare, nameof(TradeRule.MustNotExceedMaximum))] = "Cena za akcję nie może przekraczać {0:N0}.",
            [(TradeField.CommissionPercent, ValidationMessageKeys.Required)] = "Podaj prowizję.",
            [(TradeField.CommissionPercent, ValidationMessageKeys.NotANumber)] = "Pole Prowizja % musi być liczbą.",
            [(TradeField.CommissionPercent, nameof(TradeRule.MustNotBeNegative))] = "Prowizja nie może być ujemna.",
            [(TradeField.CommissionPercent, nameof(TradeRule.MustNotExceedMaximum))] = "Prowizja nie może przekraczać {0:N0}.",
            [(TradeField.Currency, nameof(TradeRule.MustBeSupportedCurrency))] = "Wybrana waluta nie jest obsługiwana.",
            [(TradeField.Currency, nameof(TradeRule.MustMatchBuyCurrency))] = "Waluta musi być taka sama przy kupnie i sprzedaży.",
        },
    };
}
