using Microsoft.Playwright;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
 
namespace PlaywrightTests;
 
public abstract class BaseTest
{
    private IPlaywright _playwright = null!;
    private IBrowser _browser = null!;
    protected IBrowserContext Context = null!;
    protected IPage Page = null!;
 
    [OneTimeSetUp]
    public async Task OneTimeSetUp()
    {
        _playwright = await Playwright.CreateAsync();
        _browser = await _playwright[Environment.GetEnvironmentVariable("PLAYWRIGHT_BROWSER") ?? "chromium"].LaunchAsync(new() { Headless = true });
    }
 
    [SetUp]
    public async Task SetUp()
    {
        Context = await _browser.NewContextAsync(Utils.FailureArtifacts.Options());
 
        await Utils.FailureArtifacts.StartAsync(Context);

        Page = await Context.NewPageAsync();
    }
 
    [TearDown]
    public async Task TearDown()
    {
        await Utils.FailureArtifacts.FinishAsync(Context, Page,
            TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Failed);

        await Context.CloseAsync();
    }
 
    [OneTimeTearDown]
    public async Task OneTimeTearDown()
    {
        await _browser.CloseAsync();
        _playwright.Dispose();
    }
}