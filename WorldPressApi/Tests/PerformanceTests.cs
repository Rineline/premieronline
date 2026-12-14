using Microsoft.Extensions.Logging;
using NUnit.Framework;
using PlaywrightTests.WordPressApi.Utils;

namespace PlaywrightTests.WordPressApi.Tests;

[TestFixture]
[Order(3)]
[NonParallelizable]
public class PerformanceTests : ApiTestBase
{
    [Test]
    public async Task GetAllPosts_ShouldRespondInAcceptableTime()
    {
        var (response, ms) = await PerformanceHelper.Measure(
            () => AnonymousPostsApi.GetAllPostsAsync());

        Logger.LogInformation(
            "GET all posts response time: {ElapsedMs} ms",
            ms);

        await AnonymousPostsApi.ShouldBeSuccessfulAsync(response);

        if (ms > 1000)
        {
            Logger.LogWarning(
                "GET all posts response time exceeds 1000 ms: {ElapsedMs} ms",
                ms);
        }

        Assert.That(
            ms,
            Is.LessThan(2000),
            "GET all posts response time exceeds acceptable limit");
    }

    [Test]
    public async Task GetSinglePost_ShouldRespondInAcceptableTime()
    {
        var (response, ms) = await PerformanceHelper.Measure(
            () => AnonymousPostsApi.GetPostByIdAsync(1));

        Logger.LogInformation(
            "GET single post response time: {ElapsedMs} ms. Status: {Status}",
            ms,
            response.Status);

        if (ms > 800)
        {
            Logger.LogWarning(
                "GET single post response time exceeds 800 ms: {ElapsedMs} ms",
                ms);
        }

        Assert.That(
            ms,
            Is.LessThan(1500),
            "GET single post response time exceeds acceptable limit");
    }
}