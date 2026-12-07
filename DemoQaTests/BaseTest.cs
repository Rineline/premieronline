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
        _browser = await _playwright.Chromium.LaunchAsync(new() { Headless = true });
    }
 
    [SetUp]
    public async Task SetUp()
    {
        Context = await _browser.NewContextAsync();
 
        // await Context.Tracing.StartAsync(new()
        // {
        //     Screenshots = true,
        //     Snapshots = true,
        //     Sources = true,      
        //     Title = TestContext.CurrentContext.Test.Name
        // });
 
        Page = await Context.NewPageAsync();
    }
 
    [TearDown]
    public async Task TearDown()
    {
        // var failed = TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Failed;
 
        // if (failed)
        // {
        //     var name = string.Concat(TestContext.CurrentContext.Test.Name
        //         .Split(Path.GetInvalidFileNameChars()));
        //     var path = Path.Combine("traces", $"{name}_{DateTime.Now:HHmmss}.zip");
 
        //     await Context.Tracing.StopAsync(new() { Path = path });
        //     TestContext.AddTestAttachment(path);   
        // }
        // else
        // {
        //     await Context.Tracing.StopAsync();     
        // }
 
        await Context.CloseAsync();
    }
 
    [OneTimeTearDown]
    public async Task OneTimeTearDown()
    {
        await _browser.CloseAsync();
        _playwright.Dispose();
    }
}