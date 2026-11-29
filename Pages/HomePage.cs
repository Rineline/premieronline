using Microsoft.Playwright;
using PlaywrightTests.Config;
using static Microsoft.Playwright.Assertions;

namespace PlaywrightTests.Pages;
public class HomePage
{
    private readonly IPage _page;
    public HomePage(IPage page)
    {
        _page = page;
    }

    public async Task OpenAsync()=>await _page.GotoAsync($"{TestConfig.BaseUrl}/");

    public async Task HomeTitleAsync()
    {
        await Expect(_page).ToHaveTitleAsync("Premier Online - leading provider of online event registration for sports events");
    }
    
}

