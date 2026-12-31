using System.Globalization;
using FluentAssertions;
using StockCalculator.Core.Validation;
using StockCalculator.Web.Forms;
using StockCalculator.Web.Localization;

namespace StockCalculator.Web.Tests;

public class UiLanguageTests
{
    private const char NonBreakingSpace = '\u00A0';

    public static TheoryData<TradeField, string> ReportableErrors => new()
    {
        { TradeField.Quantity, ValidationMessageKeys.Required },
        { TradeField.Quantity, ValidationMessageKeys.NotANumber },
        { TradeField.Quantity, nameof(TradeRule.MustBePositive) },
        { TradeField.Quantity, nameof(TradeRule.MustNotExceedMaximum) },
        { TradeField.Quantity, nameof(TradeRule.MustNotExceedBuyQuantity) },
        { TradeField.PricePerShare, ValidationMessageKeys.Required },
        { TradeField.PricePerShare, ValidationMessageKeys.NotANumber },
        { TradeField.PricePerShare, nameof(TradeRule.MustBePositive) },
        { TradeField.PricePerShare, nameof(TradeRule.MustNotExceedMaximum) },
        { TradeField.CommissionPercent, ValidationMessageKeys.Required },
        { TradeField.CommissionPercent, ValidationMessageKeys.NotANumber },
        { TradeField.CommissionPercent, nameof(TradeRule.MustNotBeNegative) },
        { TradeField.CommissionPercent, nameof(TradeRule.MustNotExceedMaximum) },
        { TradeField.Currency, nameof(TradeRule.MustBeSupportedCurrency) },
        { TradeField.Currency, nameof(TradeRule.MustMatchBuyCurrency) },
    };

    [Theory]
    [MemberData(nameof(ReportableErrors))]
    public void ValidationMessage_ForReportableError_IsTranslatedInEveryLanguage(TradeField field, string key)
    {
        var messages = UiLanguage.All.Select(language => language.ValidationMessage(field, key)).ToArray();

        messages.Should().OnlyHaveUniqueItems().And.NotContain(key);
    }

    [Fact]
    public void ValidationMessage_WithLimit_FormatsLimitInLanguageCulture()
    {
        UiLanguage.English.ValidationMessage(TradeField.Quantity, nameof(TradeRule.MustNotExceedMaximum))
            .Should().Be("Number of shares cannot exceed 1,000,000,000,000.");
    }

    [Fact]
    public void TradeFields_MatchFormModelProperties()
    {
        Enum.GetNames<TradeField>().Should()
            .BeEquivalentTo(typeof(TradeFormModel).GetProperties().Select(property => property.Name));
    }

    [Theory]
    [InlineData("pl-PL", "pl")]
    [InlineData("en-GB", "en")]
    [InlineData("de-DE", "pl")]
    public void FromCulture_ReturnsMatchingLanguageOrPolish(string cultureName, string expectedCode)
    {
        UiLanguage.FromCulture(CultureInfo.GetCultureInfo(cultureName)).Code.Should().Be(expectedCode);
    }

    [Fact]
    public void Money_UsesLanguageSeparatorsAndSelectedCurrency()
    {
        UiLanguage.Polish.Format.Money(-1234.5m, "PLN").Should().Be($"-1{NonBreakingSpace}234,50{NonBreakingSpace}zł");
        UiLanguage.English.Format.Money(-1234.5m, "PLN").Should().Be($"-1,234.50{NonBreakingSpace}zł");
        UiLanguage.English.Format.Money(1234.5m, "EUR").Should().Be($"1,234.50{NonBreakingSpace}EUR");
    }
}
