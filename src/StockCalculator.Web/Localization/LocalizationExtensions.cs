using Microsoft.AspNetCore.Localization;

namespace StockCalculator.Web.Localization;

public static class LocalizationExtensions
{
    public const string CultureCookieName = "StockCalculator.Culture";

    public static IServiceCollection AddUiLocalization(this IServiceCollection services)
    {
        services.Configure<RequestLocalizationOptions>(options =>
        {
            var cultures = UiLanguage.All.Select(language => language.Culture).ToArray();
            options.DefaultRequestCulture = new RequestCulture(UiLanguage.Default.Culture);
            options.SupportedCultures = cultures;
            options.SupportedUICultures = cultures;
            options.RequestCultureProviders = [new CookieRequestCultureProvider { CookieName = CultureCookieName }];
        });
        services.AddScoped<LanguageSelector>();
        services.AddCascadingValue(provider => provider.GetRequiredService<LanguageSelector>().Source);
        return services;
    }

    public static string ToCultureCookieValue(this UiLanguage language) =>
        CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(language.Culture));
}
