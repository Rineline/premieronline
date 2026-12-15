using Microsoft.Playwright;

namespace PlaywrightTests.Bdd.Support;

public sealed class PlaywrightFixture
{
    private IPlaywright? _playwright;
    private IBrowser? _browser;
    private IBrowserContext? _context;
    private IPage? _page;

    public IPage Page => _page
        ?? throw new InvalidOperationException("The page is initialized in BeforeScenario.");

    public bool HasOpenPage => _page is { IsClosed: false };

    public async Task StartAsync()
    {
        _playwright = await Playwright.CreateAsync();
        _browser = await _playwright.Chromium.LaunchAsync(new()
        {
            Headless = Environment.GetEnvironmentVariable("HEADED") != "1"
        });
        _context = await _browser.NewContextAsync();
        _page = await _context.NewPageAsync();
    }

    public async Task StopAsync()
    {
        try
        {
            if (_context is not null)
                await _context.CloseAsync();
        }
        finally
        {
            try
            {
                if (_browser is not null)
                    await _browser.CloseAsync();
            }
            finally
            {
                _playwright?.Dispose();
                _page = null;
                _context = null;
                _browser = null;
                _playwright = null;
            }
        }
    }
}
