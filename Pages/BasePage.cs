using System.Text.RegularExpressions;
using Microsoft.Extensions.Logging;
using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace PlaywrightTests.Pages;

public abstract class BasePage
{
    protected readonly IPage Page;
    protected readonly ILogger Logger;

    protected BasePage(IPage page, ILogger logger)
    {
        Page = page;
        Logger = logger;
    }

    // ───────────── CLICK ─────────────

    protected async Task ClickAsync(ILocator locator, string elementName, LocatorClickOptions? options = null)
    {
        Logger.LogInformation("Click -> '{Element}'", elementName);
        try
        {
            await ShouldBeVisibleAsync(locator, elementName);
            await ShouldBeEnabledAsync(locator, elementName);
            await locator.ClickAsync(options);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Click FAILED -> '{Element}'", elementName);
            throw;
        }
    }

    protected Task ClickByRoleAsync(ILocator scope, AriaRole role, string name, LocatorClickOptions? options = null)
        => ClickAsync(scope.GetByRole(role, new() { Name = name }), $"{role}: {name}", options);

    protected Task ClickByTextAsync(ILocator scope, string text, LocatorClickOptions? options = null)
        => ClickAsync(scope.GetByText(text), $"Text: {text}", options);

    protected async Task ClickAndWaitForUrlAsync(ILocator locator, string elementName, string urlPattern)
    {
        Logger.LogInformation("Click + wait URL '{Url}' -> '{Element}'", urlPattern, elementName);
        try
        {
            await locator.ClickAsync();
            await Page.WaitForURLAsync(urlPattern);
            Logger.LogDebug("Navigated -> {Url}", Page.Url);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Click + wait URL FAILED -> '{Element}' (current: {Url})", elementName, Page.Url);
            throw;
        }
    }

    protected async Task DoubleClickAsync(ILocator locator, string elementName)
    {
        Logger.LogInformation("DoubleClick -> '{Element}'", elementName);
        await locator.DblClickAsync();
    }

    protected Task RightClickAsync(ILocator locator, string elementName)
        => ClickAsync(locator, elementName, new() { Button = MouseButton.Right });

    // ───────────── FILL ─────────────

    protected async Task FillAsync(
        ILocator locator,
        string value,
        string elementName,
        bool isSensitive = false,
        LocatorFillOptions? options = null)
    {
        Logger.LogInformation("Fill -> '{Element}' = '{Value}'", elementName, isSensitive ? "***" : value);
        try
        {
            await locator.FillAsync(value, options);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Fill FAILED -> '{Element}'", elementName);
            throw;
        }
    }

    protected async Task ClearAsync(ILocator locator, string elementName)
    {
        Logger.LogInformation("Clear -> '{Element}'", elementName);
        await locator.ClearAsync();
    }

    protected async Task TypeAsync(ILocator locator, string value, string elementName, bool isSensitive = false)
    {
        Logger.LogInformation("Type -> '{Element}' = '{Value}'", elementName, isSensitive ? "***" : value);
        await locator.PressSequentiallyAsync(value);
    }

    // ───────────── VISIBLE / STATE ─────────────

    protected async Task ShouldBeVisibleAsync(ILocator locator, string elementName)
    {
        Logger.LogInformation("Expect visible -> '{Element}'", elementName);
        try
        {
            await Expect(locator).ToBeVisibleAsync();
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Expect visible FAILED -> '{Element}'", elementName);
            throw;
        }
    }

    protected async Task ShouldBeHiddenAsync(ILocator locator, string elementName)
    {
        Logger.LogInformation("Expect hidden -> '{Element}'", elementName);
        await Expect(locator).ToBeHiddenAsync();
    }

    protected async Task ShouldBeEnabledAsync(ILocator locator, string elementName)
    {
        Logger.LogInformation("Expect enabled -> '{Element}'", elementName);
        await Expect(locator).ToBeEnabledAsync();
    }

    protected async Task ShouldBeDisabledAsync(ILocator locator, string elementName)
    {
        Logger.LogInformation("Expect disabled -> '{Element}'", elementName);
        await Expect(locator).ToBeDisabledAsync();
    }

    // ───────────── VALUE / TEXT / ATTRIBUTES ─────────────

    protected async Task ShouldHaveValueAsync(ILocator locator, string expected, string elementName, bool isSensitive = false)
    {
        Logger.LogInformation("Expect value -> '{Element}' == '{Value}'", elementName, isSensitive ? "***" : expected);
        await Expect(locator).ToHaveValueAsync(expected);
    }

    protected async Task ShouldHaveTextAsync(ILocator locator, string expected, string elementName)
    {
        Logger.LogInformation("Expect text -> '{Element}' == '{Text}'", elementName, expected);
        await Expect(locator).ToHaveTextAsync(expected);
    }

    protected async Task ShouldHavePlaceholderAsync(ILocator locator, string expected, string elementName)
    {
        Logger.LogInformation("Expect placeholder -> '{Element}' == '{Text}'", elementName, expected);
        await Expect(locator).ToHaveAttributeAsync("placeholder", expected);
    }

    protected async Task ShouldHaveUrlAsync(string urlPattern)
    {
        Logger.LogInformation("Expect URL -> '{Url}'", urlPattern);
        await Expect(Page).ToHaveURLAsync(new Regex(urlPattern));
    }

    protected async Task ShouldHaveAttributeAsync(
    ILocator locator,
    string attribute,
    string expected,
    string elementName)
    {
        Logger.LogInformation(
            "Expect attribute -> '{Element}', '{Attribute}' == '{Value}'",
            elementName, attribute, expected);

        await Expect(locator)
            .ToHaveAttributeAsync(attribute, expected);
    }
}