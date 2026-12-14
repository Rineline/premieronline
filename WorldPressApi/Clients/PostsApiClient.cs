using System.Globalization;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Playwright;
using NUnit.Framework;
using PlaywrightTests.Config;
using PlaywrightTests.WordPressApi.Utils;
using System.Net;

namespace PlaywrightTests.WordPressApi.Clients;

public class PostsApiClient : BaseApiClient
{
    private const string Posts = "posts";
    private const string WpDateFormat = "yyyy-MM-dd'T'HH:mm:ss";
    public PostsApiClient(IAPIRequestContext api)
        : base(api, ApiTestLogger.For<PostsApiClient>())
    {
    }

    // ───────────── CREATE ─────────────

    public Task<IAPIResponse> CreatePostAsync(object data)
        => PostAsync(Posts, data);

    // ───────────── READ ─────────────

    public Task<IAPIResponse> GetAllPostsAsync()
        => GetAsync(Posts);

    public Task<IAPIResponse> GetPostByIdAsync(int id)
        => GetAsync($"{Posts}/{id}");

    // ───────────── UPDATE ─────────────

    public Task<IAPIResponse> UpdatePostAsync(
        int id,
        object data)
        => PutAsync($"{Posts}/{id}", data);

    // ───────────── PATCH ─────────────

    public Task<IAPIResponse> PatchPostAsync(
        int id,
        object data)
        => PatchAsync($"{Posts}/{id}", data);

    // ───────────── DELETE ─────────────

    public Task<IAPIResponse> DeletePostAsync(
        int id,
        bool force = true)
        => DeleteAsync(
            $"{Posts}/{id}?force={force.ToString().ToLowerInvariant()}");

    // ───────────── FILTERING ─────────────

    public Task<IAPIResponse> GetPostsByStatusAsync(string status)
        => GetAsync($"{Posts}?status={Uri.EscapeDataString(status)}");

    // ───────────── PAGINATION ─────────────

    public Task<IAPIResponse> GetPostsByPageSizeAsync(int perPage)
        => GetAsync($"{Posts}?per_page={perPage}");

    // ───────────── RESPONSE DATA ─────────────

    public async Task<int> GetPostIdAsync(IAPIResponse response)
    {
        var post = await GetJsonAsync(response);

        ShouldHaveField(post, "id");

        var property = post.GetProperty("id");

        Assert.That(
            property.ValueKind,
            Is.EqualTo(JsonValueKind.Number),
            "Post ID must be a number");

        Assert.That(
            property.TryGetInt32(out var id),
            Is.True,
            "Post ID must be a valid Int32");

        Assert.That(
            id,
            Is.GreaterThan(0),
            "Post ID must be greater than zero");

        Logger.LogInformation("Received post ID -> {Id}", id);

        return id;
    }

    // ───────────── POST ID ─────────────

    public async Task ShouldHavePostIdAsync(
        IAPIResponse response,
        int expectedId)
    {
        var post = await GetJsonAsync(response);

        ShouldHaveIntValue(post, "id", expectedId);
    }

    // ───────────── POST TITLE ─────────────

    public async Task ShouldHavePostTitleAsync(
        IAPIResponse response,
        string expectedTitle)
    {
        Logger.LogInformation(
            "Expect post title -> '{Title}'",
            expectedTitle);

        var post = await GetJsonAsync(response);

        ShouldHaveField(post, "title");

        var title = post.GetProperty("title");

        ShouldHaveStringValue(
            title, "rendered", expectedTitle);
    }

    // ───────────── POST CONTENT ─────────────

    public async Task ShouldHavePostContentContainingAsync(
    IAPIResponse response,
    string expectedContent)
    {
        Logger.LogInformation(
            "Expect post content containing -> '{Content}'",
            expectedContent);

        var post = await GetJsonAsync(response);

        ShouldHaveField(post, "content");

        var content = post.GetProperty("content");

        ShouldHaveStringContaining(
            content, "rendered", expectedContent);
    }

    // ───────────── POST STATUS ─────────────

    public async Task ShouldHavePostStatusAsync(
        IAPIResponse response,
        string expectedStatus)
    {
        Logger.LogInformation(
            "Expect post status -> '{Status}'",
            expectedStatus);

        var post = await GetJsonAsync(response);

        ShouldHaveStringValue(
            post, "status", expectedStatus);
    }

    // ───────────── REQUIRED FIELDS ─────────────

    public async Task ShouldHaveRequiredFieldsAsync(
        IAPIResponse response)
    {
        var post = await GetJsonAsync(response);

        ShouldHaveRequiredFields(post);
    }

    private void ShouldHaveRequiredFields(JsonElement post)
    {
        ShouldHaveFields(
            post,
            "id",
            "title",
            "content",
            "date");
    }

    // ───────────── POSTS COLLECTION ─────────────

    public async Task ShouldHavePostsAsync(
        IAPIResponse response)
    {
        var posts = await GetJsonAsync(response);

        ShouldBeNotEmptyArray(posts);
    }

    public async Task ShouldHaveFirstPostRequiredFieldsAsync(
        IAPIResponse response)
    {
        var posts = await GetJsonAsync(response);

        ShouldBeNotEmptyArray(posts);

        ShouldHaveRequiredFields(posts[0]);
    }

    // ───────────── DATE FORMAT ─────────────

    public async Task ShouldHaveValidDateAsync(
        IAPIResponse response,
        string field = "date")
    {
        Logger.LogInformation(
            "Expect valid WordPress date -> '{Field}'",
            field);

        var post = await GetJsonAsync(response);

        ShouldHaveField(post, field);

        var property = post.GetProperty(field);

        Assert.That(
            property.ValueKind,
            Is.EqualTo(JsonValueKind.String),
            $"Field '{field}' must be a string");

        var value = property.GetString();

        Assert.That(
            value,
            Does.Match(
                @"^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}$"),
            $"'{field}' has unexpected format: {value}");

        Assert.That(
            DateTime.TryParseExact(
                value,
                WpDateFormat,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out _),
            Is.True,
            $"'{field}' is not a valid date: {value}");
    }

    // ───────────── POST LINK ─────────────

    public async Task ShouldHaveValidLinkAsync(
        IAPIResponse response)
    {
        Logger.LogInformation("Expect valid post link");

        var post = await GetJsonAsync(response);

        ShouldHaveField(post, "link");

        var property = post.GetProperty("link");

        Assert.That(
            property.ValueKind,
            Is.EqualTo(JsonValueKind.String),
            "Post link must be a string");

        var value = property.GetString();

        Assert.That(
            Uri.TryCreate(value, UriKind.Absolute, out var uri),
            Is.True,
            $"Post link is not an absolute URL: {value}");

        Assert.That(
            uri!.Scheme,
            Is.EqualTo(Uri.UriSchemeHttps),
            "Post link must use HTTPS");

        Assert.That(
            uri.Host,
            Is.EqualTo(new Uri(ApiConfig.BaseUrl).Host),
            "Post link contains an unexpected host");
    }

    // ───────────── DELETE ASSERTIONS ─────────────

    public async Task ShouldBeDeletedAsync(
        IAPIResponse response)
    {
        Logger.LogInformation("Expect post to be deleted");

        var body = await GetJsonAsync(response);

        ShouldHaveBooleanValue(body, "deleted", true);
    }

    // ───────────── FILTERING ASSERTIONS ─────────────

    public async Task ShouldHaveAllPostsWithStatusAsync(
        IAPIResponse response,
        string expectedStatus)
    {
        Logger.LogInformation(
            "Expect all posts with status -> '{Status}'",
            expectedStatus);

        var posts = await GetJsonAsync(response);

        ShouldBeNotEmptyArray(posts);

        foreach (var post in posts.EnumerateArray())
        {
            ShouldHaveStringValue(
                post, "status", expectedStatus);
        }
    }

    // ───────────── SPECIAL CHARACTERS ─────────────

    public async Task ShouldHaveEncodedSpecialCharactersAsync(
        IAPIResponse response)
    {
        Logger.LogInformation(
            "Expect HTML-encoded special characters in title");

        var post = await GetJsonAsync(response);

        ShouldHaveField(post, "title");

        var title = post.GetProperty("title");

        ShouldHaveField(title, "rendered");

        var property = title.GetProperty("rendered");

        Assert.That(
            property.ValueKind,
            Is.EqualTo(JsonValueKind.String),
            "Rendered title must be a string");

        var rendered = property.GetString();

        var decodedTitle = WebUtility.HtmlDecode(rendered);

        Logger.LogDebug(
            "Rendered title: {RenderedTitle}",
            rendered);

        Logger.LogDebug(
            "Decoded title: {DecodedTitle}",
            decodedTitle);

        Assert.Multiple(() =>
        {
            Assert.That(
                rendered,
                Does.Match(@"&(?:amp|#0*38|#[xX]0*26);"),
                "Ampersand is not HTML-encoded");

            Assert.That(
                decodedTitle,
                Does.Contain("<>"),
                "Angle brackets are not preserved in the title");
        });
    }
}