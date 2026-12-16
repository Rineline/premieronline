using Microsoft.Extensions.Logging;
using PlaywrightTests.Bdd.Support;
using PlaywrightTests.Utils;
using Reqnroll;

namespace PlaywrightTests.Bdd.Hooks;

[Binding]
[Scope(Tag = "bdd")]
public sealed class PlaywrightHooks
{
    private readonly PlaywrightFixture _fixture;
    private readonly ScenarioContext _scenarioContext;
    private readonly ILogger<PlaywrightHooks> _logger = TestLogger.For<PlaywrightHooks>();

    public PlaywrightHooks(PlaywrightFixture fixture, ScenarioContext scenarioContext)
    {
        _fixture = fixture;
        _scenarioContext = scenarioContext;
    }

    [BeforeScenario(Order = 0)]
    public Task BeforeScenario() => _fixture.StartAsync();

    [AfterScenario(Order = 10000)]
    public async Task AfterScenario()
    {
        bool failed = _scenarioContext.TestError is not null;

        try
        {
            await _fixture.SaveArtifactsAsync(failed);
            if (failed && _fixture.HasOpenPage && PlaywrightTests.Utils.FailureArtifacts.Enabled)
            {
                try
                {
                    string directory = Path.Combine(
                        TestContext.CurrentContext.WorkDirectory, "TestResults", "Screenshots");
                    Directory.CreateDirectory(directory);
                    string path = Path.Combine(directory, $"failure-{Guid.NewGuid():N}.png");

                    await _fixture.Page.ScreenshotAsync(new()
                    {
                        Path = path,
                        FullPage = true,
                        Timeout = 10000
                    });
                    TestContext.AddTestAttachment(path, _scenarioContext.ScenarioInfo.Title);
                    _logger.LogInformation("Failure screenshot: {Path}", path);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Could not capture the failure screenshot.");
                }
            }
        }
        finally
        {
            try
            {
                await _fixture.StopAsync();
            }
            catch (Exception ex) when (failed)
            {
                _logger.LogWarning(ex, "Browser cleanup failed after a scenario failure.");
            }
        }
    }
}
