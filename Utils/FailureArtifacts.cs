using Microsoft.Playwright;
using NUnit.Framework.Interfaces;

namespace PlaywrightTests.Utils;

// Record only synthetic data: traces and video may contain full HTTP requests and DOM.
public static class FailureArtifacts
{
    public static bool Enabled => Environment.GetEnvironmentVariable("CAPTURE_DIAGNOSTICS") == "true";
    public static string DirectoryPath => Path.Combine(System.IO.Directory.GetCurrentDirectory(), "TestResults", "diagnostics");
    public static BrowserNewContextOptions Options()
    {
        if (!Enabled) return new();
        System.IO.Directory.CreateDirectory(DirectoryPath);
        return new() { RecordVideoDir = DirectoryPath };
    }
    public static async Task StartAsync(IBrowserContext context)
    {
        if (Enabled) await context.Tracing.StartAsync(new() { Screenshots = true, Snapshots = true });
    }
    public static async Task FinishAsync(IBrowserContext context, IPage page, bool failed)
    {
        if (!Enabled) return;
        var prefix = Path.Combine(DirectoryPath, Guid.NewGuid().ToString("N"));
        try
        {
            if (failed && !page.IsClosed)
                await page.ScreenshotAsync(new() { Path = prefix + ".png", FullPage = true });
            await context.Tracing.StopAsync(new() { Path = failed ? prefix + ".zip" : null });
        }
        finally
        {
            await context.CloseAsync();
            if (!failed && page.Video is not null) await page.Video.DeleteAsync();
        }
    }
}

public class ArtifactPageTest : Microsoft.Playwright.NUnit.PageTest
{
    public override BrowserNewContextOptions ContextOptions() => FailureArtifacts.Options();
    [SetUp]
    public Task StartRecording() => FailureArtifacts.StartAsync(Context);
    [TearDown]
    public Task SaveRecording() => FailureArtifacts.FinishAsync(Context, Page,
        TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Failed);
}
