using System.Diagnostics;
using System.Globalization;
using System.Text;

using System.Text.Json;

using Microsoft.Playwright;

using NUnit.Framework;

using static Microsoft.Playwright.Assertions;
 
namespace WordPressApiTests;
 


public abstract class ApiTestBase

{

    protected const string BaseUrl = "https://dev.emeli.in.ua/wp-json/wp/v2/";

    protected const string Posts = "posts";
 
    

    private static readonly string Username = 

        Environment.GetEnvironmentVariable("WP_USER") ?? "your_username";

    private static readonly string Password =

        Environment.GetEnvironmentVariable("WP_APP_PASSWORD") ?? "your_application_password";
 
    private IPlaywright _playwright = null!;

    protected IAPIRequestContext Api = null!;     

    protected IAPIRequestContext Anonymous = null!; 
 
    [OneTimeSetUp]

    public async Task BaseSetUp()

    {

        _playwright = await Playwright.CreateAsync();
 
        var token = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{Username}:{Password}"));
 
        Api = await _playwright.APIRequest.NewContextAsync(new()

        {

            BaseURL = BaseUrl,

            ExtraHTTPHeaders = new Dictionary<string, string>

            {

                ["Authorization"] = $"Basic {token}",

                ["Content-Type"] = "application/json"

            }

        });
 
        Anonymous = await _playwright.APIRequest.NewContextAsync(new() { BaseURL = BaseUrl });
 
        TestContext.Out.WriteLine($"Testing API endpoint: {BaseUrl}{Posts}");

    }
 
    [OneTimeTearDown]

    public async Task BaseTearDown()

    {

        await Api.DisposeAsync();

        await Anonymous.DisposeAsync();

        _playwright.Dispose();

    }
 
    protected static async Task<JsonElement> JsonOf(IAPIResponse response) =>

        (await response.JsonAsync())!.Value;
 
    protected async Task DeletePost(int id) =>

        await Api.DeleteAsync($"{Posts}/{id}?force=true");

}
 
[TestFixture]

[Order(1)]

public class CrudTests : ApiTestBase

{

private int _createdPostId;
private const string WpDateFormat = "yyyy-MM-dd'T'HH:mm:ss";
private static void AssertWpDateFormat(JsonElement post, string field)
    {
        Assert.That(post.TryGetProperty(field, out var prop), Is.True, $"'{field}' is missing");
        var value = prop.GetString();

        Assert.That(value, Does.Match(@"^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}$"), $"'{field}' has unexpected format: {value}");
        Assert.That(
            DateTime.TryParseExact(value, WpDateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out _),
            Is.True, $"'{field}' is not a valid date: {value}");
    }

        private static void AssertWpLink(JsonElement post)
    {
        Assert.That(post.TryGetProperty("link", out var prop), Is.True, "'link' is missing");
        var value = prop.GetString();

        Assert.That(Uri.TryCreate(value, UriKind.Absolute, out var uri), Is.True, $"'link' is not an absolute URL: {value}");
        Assert.That(uri!.Scheme, Is.EqualTo(Uri.UriSchemeHttps));
        Assert.That(uri.Host, Is.EqualTo(new Uri(BaseUrl).Host));
    }
 
    [Test, Order(1)]

    public async Task Create_ShouldCreateNewPost()

    {

        var postData = new

        {

            title = "Test Post from Playwright",

            content = "This is test content created via API automation",

            status = "publish",

            excerpt = "Test excerpt"

        };
 
        var response = await Api.PostAsync(Posts, new() { DataObject = postData });
 
        await Expect(response).ToBeOKAsync();

        Assert.That(response.Status, Is.EqualTo(201));

        var body = await JsonOf(response);
        AssertWpDateFormat(body, "date");

        _createdPostId = body.GetProperty("id").GetInt32();
 
        Assert.That(body.GetProperty("title").GetProperty("rendered").GetString(), Is.EqualTo(postData.title));

        Assert.That(body.GetProperty("status").GetString(), Is.EqualTo("publish"));

        TestContext.Out.WriteLine($"Created post ID: {_createdPostId}");

    }
 
    [Test, Order(2)]

    public async Task Read_ShouldGetAllPosts()

    {

        var response = await Anonymous.GetAsync(Posts);
 
        await Expect(response).ToBeOKAsync();

        var posts = await JsonOf(response);

        Assert.That(posts.ValueKind, Is.EqualTo(JsonValueKind.Array));

        Assert.That(posts.GetArrayLength(), Is.GreaterThan(0));
 
        var first = posts[0];

        Assert.Multiple(() =>

        {

            Assert.That(first.TryGetProperty("id", out _), Is.True);

            Assert.That(first.TryGetProperty("title", out _), Is.True);

            Assert.That(first.TryGetProperty("content", out _), Is.True);

        });

    }
 
    [Test, Order(3)]

    public async Task Read_ShouldGetPostById()

    {

        Assume.That(_createdPostId, Is.Not.Zero, "No post created");
 
        var response = await Anonymous.GetAsync($"{Posts}/{_createdPostId}");
 
        await Expect(response).ToBeOKAsync();

        var post = await JsonOf(response);

        Assert.Multiple(() =>

        {

            Assert.That(post.GetProperty("id").GetInt32(), Is.EqualTo(_createdPostId));

            Assert.That(post.TryGetProperty("title", out _), Is.True);

            Assert.That(post.TryGetProperty("content", out _), Is.True);

            Assert.That(post.TryGetProperty("date", out _), Is.True);

        });

    }
 
    [Test, Order(4)]

    public async Task Update_ShouldUpdateExistingPost()

    {

        Assume.That(_createdPostId, Is.Not.Zero, "No post created to update");
 
        var updateData = new

        {

            title = "Updated Test Post",

            content = "This content has been updated via API",

            excerpt = "Updated excerpt"

        };
 
        var response = await Api.PutAsync($"{Posts}/{_createdPostId}", new() { DataObject = updateData });
 
        await Expect(response).ToBeOKAsync();

        var post = await JsonOf(response);

        Assert.That(post.GetProperty("id").GetInt32(), Is.EqualTo(_createdPostId));

        Assert.That(post.GetProperty("title").GetProperty("rendered").GetString(), Is.EqualTo(updateData.title));

        Assert.That(post.GetProperty("content").GetProperty("rendered").GetString(), Does.Contain("updated"));

    }
 
    [Test, Order(5)]

    public async Task Patch_ShouldPartiallyUpdatePost()

    {

        Assume.That(_createdPostId, Is.Not.Zero, "No post created to patch");
 
        var patchData = new { title = "Patched Title Only" };

        var response = await Api.PatchAsync($"{Posts}/{_createdPostId}", new() { DataObject = patchData });
 
        await Expect(response).ToBeOKAsync();

        var post = await JsonOf(response);

        Assert.That(post.GetProperty("title").GetProperty("rendered").GetString(), Is.EqualTo(patchData.title));

    }
 
    [Test, Order(6)]

    public async Task Delete_ShouldDeletePost()

    {

        Assume.That(_createdPostId, Is.Not.Zero, "No post created to delete");
 
        // force=true is required, otherwise WordPress only moves the post to trash

        var response = await Api.DeleteAsync($"{Posts}/{_createdPostId}?force=true");
 
        await Expect(response).ToBeOKAsync();

        var body = await JsonOf(response);

        Assert.That(body.GetProperty("deleted").GetBoolean(), Is.True);
 
        var getResponse = await Anonymous.GetAsync($"{Posts}/{_createdPostId}");

        await Expect(getResponse).Not.ToBeOKAsync();

        Assert.That(getResponse.Status, Is.EqualTo(404));

    }
 
    [Test, Order(7)]

    public async Task Error_ShouldReturn404ForNonExistentPost()

    {

        var response = await Anonymous.GetAsync($"{Posts}/999999");
 
        await Expect(response).Not.ToBeOKAsync();

        Assert.That(response.Status, Is.EqualTo(404));

        var body = await JsonOf(response);

        Assert.That(body.TryGetProperty("code", out _), Is.True);

    }
 
    [Test, Order(8)]

    public async Task Error_ShouldReturn401ForUnauthorizedCreate()

    {

        var response = await Anonymous.PostAsync(Posts, new()

        {

            DataObject = new { title = "Unauthorized Post", content = "This should fail", status = "publish" }

        });
 
        await Expect(response).Not.ToBeOKAsync();

        Assert.That(response.Status, Is.EqualTo(401));

    }
 
    [Test, Order(9)]

    public async Task Filtering_ShouldFilterPostsByStatus()

    {

        var response = await Anonymous.GetAsync($"{Posts}?status=publish");
 
        await Expect(response).ToBeOKAsync();

        var posts = await JsonOf(response);

        foreach (var post in posts.EnumerateArray())

            Assert.That(post.GetProperty("status").GetString(), Is.EqualTo("publish"));

    }
 
    [Test, Order(10)]

    public async Task Pagination_ShouldRespectPerPage()

    {

        const int perPage = 5;

        var response = await Anonymous.GetAsync($"{Posts}?per_page={perPage}");
 
        await Expect(response).ToBeOKAsync();

        var posts = await JsonOf(response);

        Assert.That(posts.GetArrayLength(), Is.LessThanOrEqualTo(perPage));

    }
 
    [OneTimeTearDown]

    public async Task Cleanup()

    {

        // Safety net in case the DELETE test did not run or failed

        if (_createdPostId != 0)

            await DeletePost(_createdPostId);

    }

}
 
[TestFixture]

[Order(2)]

public class ValidationTests : ApiTestBase

{

    [Test]

    public async Task ShouldReturnErrorForInvalidStatus()

    {

        // The original test only logged the response; here we assert something meaningful.

        // WordPress allows posts without a title, so an invalid enum value is a reliable validation check.

        var response = await Api.PostAsync(Posts, new()

        {

            DataObject = new { title = "Invalid status", content = "x", status = "not_a_real_status" }

        });
 
        await Expect(response).Not.ToBeOKAsync();

        Assert.That(response.Status, Is.EqualTo(400));

        var body = await JsonOf(response);

        Assert.That(body.GetProperty("code").GetString(), Is.EqualTo("rest_invalid_param"));

        TestContext.Out.WriteLine($"Validation response: {body}");

    }
 
    [Test]

    public async Task ShouldHandleSpecialCharactersInTitle()

    {

        var data = new

        {

            title = "Test with & symbols <>\"",

            content = "Testing special characters",

            status = "draft"

        };
 
        var response = await Api.PostAsync(Posts, new() { DataObject = data });

        await Expect(response).ToBeOKAsync();
 
        var post = await JsonOf(response);

        var id = post.GetProperty("id").GetInt32();
 
        try

        {

            // WordPress HTML-encodes the rendered title

            var rendered = post.GetProperty("title").GetProperty("rendered").GetString();

            Assert.That(rendered, Does.Contain("&amp;"));

            Assert.That(rendered, Does.Contain("&lt;&gt;"));

        }

        finally

        {

            await DeletePost(id);

        }

    }

}
 
[TestFixture]

[Order(3)]

public class PerformanceTests : ApiTestBase

{

    private static async Task<(T Result, long Ms)> Measure<T>(Func<Task<T>> action)

    {

        var sw = Stopwatch.StartNew();

        var result = await action();

        sw.Stop();

        return (result, sw.ElapsedMilliseconds);

    }
 
    private async Task<int> CreateDraft(string title, string content)

    {

        var response = await Api.PostAsync(Posts, new()

        {

            DataObject = new { title, content, status = "draft" }

        });

        await Expect(response).ToBeOKAsync();

        return (await JsonOf(response)).GetProperty("id").GetInt32();

    }
 
    [Test]

    public async Task GetAllPosts_ShouldRespondInAcceptableTime()

    {

        var (response, ms) = await Measure(() => Anonymous.GetAsync(Posts));
 
        await Expect(response).ToBeOKAsync();

        TestContext.Out.WriteLine($"GET all posts response time: {ms}ms");

        Assert.That(ms, Is.LessThan(2000));

        if (ms > 1000) TestContext.Out.WriteLine($"Warning: response time {ms}ms exceeds 1 second");

    }
 
    [Test]

    public async Task GetSinglePost_ShouldRespondInAcceptableTime()

    {

        var (_, ms) = await Measure(() => Anonymous.GetAsync($"{Posts}/1"));
 
        TestContext.Out.WriteLine($"GET single post response time: {ms}ms");

        Assert.That(ms, Is.LessThan(1500));

        if (ms > 800) TestContext.Out.WriteLine($"Warning: single post response time {ms}ms exceeds 800ms");

    }
 
    [Test]

    public async Task PostCreate_ShouldRespondInAcceptableTime()

    {

        var (response, ms) = await Measure(() => Api.PostAsync(Posts, new()

        {

            DataObject = new { title = "Performance Test Post", content = "Testing POST request speed", status = "draft" }

        }));
 
        await Expect(response).ToBeOKAsync();

        TestContext.Out.WriteLine($"POST create post response time: {ms}ms");

        Assert.That(ms, Is.LessThan(3000));
 
        await DeletePost((await JsonOf(response)).GetProperty("id").GetInt32());

    }
 
    [Test]

    public async Task PutUpdate_ShouldRespondInAcceptableTime()

    {

        var id = await CreateDraft("Post to Update", "Initial content");

        try

        {

            var (response, ms) = await Measure(() => Api.PutAsync($"{Posts}/{id}", new()

            {

                DataObject = new { title = "Updated Title", content = "Updated content" }

            }));
 
            await Expect(response).ToBeOKAsync();

            TestContext.Out.WriteLine($"PUT update post response time: {ms}ms");

            Assert.That(ms, Is.LessThan(3000));

        }

        finally

        {

            await DeletePost(id);

        }

    }
 
    [Test]

    public async Task Delete_ShouldRespondInAcceptableTime()

    {

        var id = await CreateDraft("Post to Delete", "Will be deleted");
 
        var (response, ms) = await Measure(() => Api.DeleteAsync($"{Posts}/{id}?force=true"));
 
        await Expect(response).ToBeOKAsync();

        TestContext.Out.WriteLine($"DELETE post response time: {ms}ms");

        Assert.That(ms, Is.LessThan(2000));

    }
 
    [Test]

    public async Task ConcurrentGets_AverageResponseTime()

    {

        const int count = 5;
 
        var tasks = Enumerable.Range(0, count)

            .Select(_ => Measure(() => Anonymous.GetAsync(Posts)))

            .ToArray();

        var results = await Task.WhenAll(tasks);
 
        foreach (var r in results)

            await Expect(r.Result).ToBeOKAsync();
 
        var times = results.Select(r => r.Ms).ToArray();

        var avg = times.Average();
 
        TestContext.Out.WriteLine("Concurrent requests stats:");

        TestContext.Out.WriteLine($"  - Average: {avg:F2}ms");

        TestContext.Out.WriteLine($"  - Min: {times.Min()}ms");

        TestContext.Out.WriteLine($"  - Max: {times.Max()}ms");

        TestContext.Out.WriteLine($"  - All times: {string.Join(", ", times)}ms");
 
        Assert.That(avg, Is.LessThan(2500));

    }
 
    [Test]

    public async Task SequentialLoad_Performance()

    {

        const int count = 10;

        var times = new List<long>();

        var total = Stopwatch.StartNew();
 
        for (var i = 0; i < count; i++)

        {

            var (response, ms) = await Measure(() => Anonymous.GetAsync($"{Posts}?per_page=5"));

            await Expect(response).ToBeOKAsync();

            times.Add(ms);

        }
 
        total.Stop();

        var avg = times.Average();
 
        TestContext.Out.WriteLine($"Sequential load test ({count} requests):");

        TestContext.Out.WriteLine($"  - Total time: {total.ElapsedMilliseconds}ms");

        TestContext.Out.WriteLine($"  - Average per request: {avg:F2}ms");

        TestContext.Out.WriteLine($"  - Requests per second: {count / total.Elapsed.TotalSeconds:F2}");
 
        Assert.That(avg, Is.LessThan(2000));

    }
 
    [Test]

    public async Task ResponseTime_ByPaginationSize()

    {

        var sizes = new[] { 1, 5, 10, 20, 50 };

        var results = new List<(int Size, long Ms)>();
 
        foreach (var size in sizes)

        {

            var (response, ms) = await Measure(() => Anonymous.GetAsync($"{Posts}?per_page={size}"));

            await Expect(response).ToBeOKAsync();

            results.Add((size, ms));

        }
 
        TestContext.Out.WriteLine("Response time by page size:");

        foreach (var r in results)

            TestContext.Out.WriteLine($"  - {r.Size} posts: {r.Ms}ms");
 
        foreach (var r in results)

            Assert.That(r.Ms, Is.LessThan(3000));

    }

}
 