using System.Net;
using FluentAssertions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using StockCalculator.Web.Localization;

namespace StockCalculator.Web.Tests;

public sealed class HomePageLanguageTests(HomePageLanguageTests.OfflineApplication application)
    : IClassFixture<HomePageLanguageTests.OfflineApplication>
{
    [Fact]
    public async Task HomePage_WithoutCookie_IsPolishRegardlessOfBrowserLanguage()
    {
        var html = await GetHomePageAsync(request => request.Headers.Add("Accept-Language", "en-GB"));

        html.Should().Contain("<html lang=\"pl\"").And.Contain("Ilość akcji");
    }

    [Fact]
    public async Task HomePage_WithEnglishCookie_IsEnglish()
    {
        var html = await GetHomePageAsync(request => AddCultureCookie(request, UiLanguage.English.ToCultureCookieValue()));

        html.Should().Contain("<html lang=\"en\"").And.Contain("Number of shares").And.NotContain("Ilość akcji");
    }

    [Theory]
    [InlineData("c=de-DE|uic=de-DE")]
    [InlineData("invalid")]
    public async Task HomePage_WithUnsupportedCookie_FallsBackToPolish(string cookieValue)
    {
        var html = await GetHomePageAsync(request => AddCultureCookie(request, cookieValue));

        html.Should().Contain("<html lang=\"pl\"");
    }

    private static void AddCultureCookie(HttpRequestMessage request, string value) =>
        request.Headers.Add("Cookie", $"{LocalizationExtensions.CultureCookieName}={Uri.EscapeDataString(value)}");

    private async Task<string> GetHomePageAsync(Action<HttpRequestMessage> configure)
    {
        using var client = application.CreateClient();
        using var request = new HttpRequestMessage(HttpMethod.Get, "/");
        configure(request);
        using var response = await client.SendAsync(request);
        response.EnsureSuccessStatusCode();
        return WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync());
    }

    public sealed class OfflineApplication : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder) =>
            builder.ConfigureTestServices(services => services.RemoveAll<IHostedService>());
    }
}
