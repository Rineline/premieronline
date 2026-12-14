using System.Text;
using Microsoft.Extensions.Logging;
using Microsoft.Playwright;
using NUnit.Framework;
using PlaywrightTests.Config;
using PlaywrightTests.WordPressApi.Utils;
using PlaywrightTests.WordPressApi.Clients;

namespace PlaywrightTests.WordPressApi.Tests;

public abstract class ApiTestBase
{
    private IPlaywright? _playwright;

    private IAPIRequestContext? _api;
    private IAPIRequestContext? _anonymous;

    protected PostsApiClient PostsApi { get; private set; } = null!;
    protected PostsApiClient AnonymousPostsApi { get; private set; } = null!;

    protected ILogger Logger { get; private set; } = null!;

    // ───────────── SETUP ─────────────

    [OneTimeSetUp]
    public async Task ApiSetupAsync()
    {
        Logger = ApiTestLogger.For<ApiTestBase>();

        Logger.LogInformation(
            "Initialize API test environment");

        _playwright = await Playwright.CreateAsync();

        // Authorized API context
        _api = await _playwright.APIRequest.NewContextAsync(new()
        {
            BaseURL = ApiConfig.BaseUrl,

            ExtraHTTPHeaders = new Dictionary<string, string>
            {
                ["Authorization"] = CreateAuthorizationHeader(),
                ["Content-Type"] = "application/json"
            }
        });

        Logger.LogInformation("Authorized API context created");

        // Anonymous API context
        _anonymous = await _playwright.APIRequest.NewContextAsync(new()
        {
            BaseURL = ApiConfig.BaseUrl,

            ExtraHTTPHeaders = new Dictionary<string, string>
            {
                ["Content-Type"] = "application/json"
            }
        });

        Logger.LogInformation("Anonymous API context created");

        // Initialize API clients
        PostsApi = new PostsApiClient(_api);
        AnonymousPostsApi = new PostsApiClient(_anonymous);

        Logger.LogInformation(
            "API test environment initialized. Base URL: {BaseUrl}",
            ApiConfig.BaseUrl);
    }

    // ───────────── AUTHORIZATION ─────────────

    private static string CreateAuthorizationHeader()
    {
        var credentials =
            $"{ApiConfig.Username}:{ApiConfig.Password}";

        var token = Convert.ToBase64String(
            Encoding.UTF8.GetBytes(credentials));

        return $"Basic {token}";
    }

    [SetUp]
    public void LogTestStart()
    {
        Logger.LogInformation(
            "========== START TEST: {TestName} ==========",
            TestContext.CurrentContext.Test.Name);
    }
    // ───────────── TEARDOWN ─────────────

    [OneTimeTearDown]
    public async Task ApiTearDownAsync()
    {
        Logger.LogInformation("Dispose API test environment");

        try
        {
            if (_api is not null)
            {
                await _api.DisposeAsync();

                Logger.LogInformation(
                    "Authorized API context disposed");
            }
        }
        finally
        {
            try
            {
                if (_anonymous is not null)
                {
                    await _anonymous.DisposeAsync();

                    Logger.LogInformation(
                        "Anonymous API context disposed");
                }
            }
            finally
            {
                _playwright?.Dispose();

                Logger.LogInformation("Playwright disposed");
            }
        }
    }

    [TearDown]
    public void LogTestEnd()
    {
        Logger.LogInformation(
            "========== END TEST: {TestName} | Result: {Result} =========="
            + Environment.NewLine,
            TestContext.CurrentContext.Test.Name,
            TestContext.CurrentContext.Result.Outcome.Status);
    }
}