using static Microsoft.Playwright.Assertions;
using PlaywrightTests.Config;
using Microsoft.Playwright;
using PlaywrightTests.Pages;
using PlaywrightTests.Utils;

namespace PlaywrightTests.Components;

public class HeaderComponent : BasePage
{
    public HeaderComponent(IPage page)
    : base(page, TestLogger.For<HeaderComponent>())
    {
        Root = page.Locator("header");
    }
    
    // ───────────── ROOT ─────────────
    public ILocator Root { get; }

    // ───────────── LOGO ─────────────
    public ILocator Logo =>
    Root.GetByRole(AriaRole.Link,
        new() { Name = "Premier Online", Exact = true });
    public ILocator LogoImage =>
    Logo.GetByRole(AriaRole.Img);

    // ───────────── NAVIGATION ─────────────
    private ILocator Navigation =>
      Root.GetByRole(AriaRole.Navigation);

        private ILocator NavMenu =>
        Navigation.GetByRole(AriaRole.List);

    public ILocator EventsLink =>
        NavMenu.GetByRole(AriaRole.Link,
            new() { Name = "Events", Exact = true });

    public ILocator RatingsLink =>
        NavMenu.GetByRole(AriaRole.Link,
            new() { Name = "Ratings", Exact = true });

    public ILocator HelpLink =>
        NavMenu.GetByText("Help", new() { Exact = true });

    public ILocator ArabicLink =>
        NavMenu.GetByText("عربى", new() { Exact = true });


    // ───────────── AUTHORIZATION ─────────────

    private ILocator SignInLink =>
        Root.GetByRole(AriaRole.Link,
            new() { Name = "Sign in", Exact = true });

    private ILocator CreateAccountLink =>
        Root.GetByRole(AriaRole.Link,
            new() { Name = "Create Account", Exact = true });

    public ILocator SignInButton =>
        SignInLink.GetByRole(AriaRole.Button,
            new() { Name = "Sign in", Exact = true });

    public ILocator CreateAccountButton =>
        CreateAccountLink.GetByRole(AriaRole.Button,
            new() { Name = "Create Account", Exact = true });

    // ───────────── SEARCH ─────────────
        public ILocator Search =>
        Root.GetByPlaceholder(
            "Search by Event Name or Organiser",
            new() { Exact = true });

    public ILocator SearchButton =>
        Root.GetByRole(AriaRole.Button,
            new() { Name = "Search", Exact = true });

    public async Task CheckLogoAsync()
    {
        await ShouldBeVisibleAsync(Logo, "Logo");
        await ShouldBeVisibleAsync(LogoImage, "LogoImage");

        await ShouldHaveAttributeAsync(
            Logo, "href", "/", "Logo");

        await ShouldHaveAttributeAsync(
            LogoImage, "alt", "Premier Online", "LogoImage");

        await ShouldHaveAttributeAsync(
            LogoImage, "src", "/images/logo.svg", "LogoImage");
    }
    public async Task CheckLinksAsync()
    {
        await ShouldBeVisibleAsync(EventsLink, "Events");
        await Expect(EventsLink).ToHaveAttributeAsync("href", "/calendar");

        await ShouldBeVisibleAsync(RatingsLink, "Ratings");
        await Expect(RatingsLink).ToHaveAttributeAsync("href", "/event-ratings");

        await ShouldBeVisibleAsync(HelpLink, "Help");
        await ShouldBeVisibleAsync(ArabicLink, "Arabic");
    }

    public async Task ClickCreateAccountButton()
    {
        await ClickAsync(CreateAccountButton, "CreateAccountButton");
        await ShouldHaveUrlAsync(@"/action/register$");
    }

    public async Task ClickSingInButton()
    {
        await ClickAsync(SignInButton, "SignInButton");
        await ShouldHaveUrlAsync(@"/action/dologin$");
    }

    public async Task CheckSearchAsync()
    {
        await Expect(Search).ToBeVisibleAsync();
    }

    public async Task CheckSearchInputAsync()
    {
        //
    }
}