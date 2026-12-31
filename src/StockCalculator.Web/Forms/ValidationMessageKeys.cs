using StockCalculator.Core.Validation;

namespace StockCalculator.Web.Forms;

/// <summary>Language-neutral keys stored in the edit context and translated only when displayed.</summary>
public static class ValidationMessageKeys
{
    public const string Required = "Required";
    public const string NotANumber = "NotANumber";

    public static string For(TradeValidationError error) => error.Rule.ToString();
}
