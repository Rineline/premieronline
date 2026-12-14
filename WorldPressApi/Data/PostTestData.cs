using PlaywrightTests.WordPressApi.Models;
using PlaywrightTests.Helper;

namespace PlaywrightTests.WordPressApi.Data;

public static class PostTestData
{
    private const string WpDateFormat =
    "yyyy-MM-dd'T'HH:mm:ss";
    // ───────────── DATE VALIDATION ─────────────

    // Static date
    public static PostRequest PostWithStaticDate()
        => new()
        {
            Title = "Post with static date",
            Content = "Testing static publication date",
            Status = "draft",
            Date = "2026-01-15T12:00:00"
        };

    // Current date
    public static PostRequest PostWithCurrentDate()
        => new()
        {
            Title = "Post with current date",
            Content = "Testing current publication date",
            Status = "draft",
            Date = DateHelper.FormatDate(
                DateHelper.DateCurrent(),
                WpDateFormat)
        };

    // Future date
    public static PostRequest PostWithFutureDate(int days = 1)
        => new()
        {
            Title = "Post with future date",
            Content = "Testing future publication date",
            Status = "draft",
            Date = DateHelper.FormatDate(
                DateHelper.DateFuture(days),
                WpDateFormat)
        };

    // Past date
    public static PostRequest PostWithPastDate(int days = 2)
        => new()
        {
            Title = "Post with past date",
            Content = "Testing past publication date",
            Status = "draft",
            Date = DateHelper.FormatDate(
                DateHelper.DatePast(days),
                WpDateFormat)
        };

    // Relative date
    public static PostRequest PostWithRelativeDate(int days)
        => new()
        {
            Title = "Post with relative date",
            Content = "Testing relative publication date",
            Status = "draft",
            Date = DateHelper.FormatDate(
                DateHelper.DateRelative(days),
                WpDateFormat)
        };

    // Invalid calendar date
    public static PostRequest PostWithInvalidDate()
        => new()
        {
            Title = "Post with invalid date",
            Content = "Testing invalid calendar date",
            Status = "draft",
            Date = "2026-02-30T15:30:00"
        };

    // Invalid date format
    public static PostRequest PostWithInvalidDateFormat()
        => new()
        {
            Title = "Post with invalid date format",
            Content = "Testing invalid date format",
            Status = "draft",
            Date = "invalid_date"
        };
    // ───────────── CREATE ─────────────

    public static PostRequest ValidPost()
        => new()
        {
            Title = "Test Post from Playwright",
            Content = "This is test content created via API automation",
            Status = "publish",
            Excerpt = "Test excerpt"
        };

    // ───────────── UPDATE ─────────────

    public static PostRequest UpdatedPost()
        => new()
        {
            Title = "Updated Test Post",
            Content = "This content has been updated via API",
            Excerpt = "Updated excerpt"
        };

    // ───────────── PATCH ─────────────

    public static PostRequest PatchedPost()
        => new()
        {
            Title = "Patched Title Only"
        };

    // ───────────── UNAUTHORIZED ─────────────

    public static PostRequest UnauthorizedPost()
        => new()
        {
            Title = "Unauthorized Post",
            Content = "This should fail",
            Status = "publish"
        };

    // ───────────── VALIDATION ─────────────

    public static PostRequest InvalidStatusPost()
        => new()
        {
            Title = "Invalid status",
            Content = "x",
            Status = "not_a_real_status"
        };

    public static PostRequest SpecialCharactersPost()
        => new()
        {
            Title = "Test with & symbols <>\"",
            Content = "Testing special characters",
            Status = "draft"
        };

    // ───────────── PERFORMANCE ─────────────

    public static PostRequest DraftPost(
        string title,
        string content)
        => new()
        {
            Title = title,
            Content = content,
            Status = "draft"
        };

    public static PostRequest PerformanceCreatePost()
        => DraftPost(
            "Performance Test Post",
            "Testing POST request speed");

    public static PostRequest PerformancePostToUpdate()
        => DraftPost(
            "Post to Update",
            "Initial content");

    public static PostRequest PerformanceUpdatedPost()
        => new()
        {
            Title = "Updated Title",
            Content = "Updated content"
        };

    public static PostRequest PerformancePostToDelete()
        => DraftPost(
            "Post to Delete",
            "Will be deleted");
}