using Microsoft.Extensions.Logging;
using NUnit.Framework;
using PlaywrightTests.WordPressApi.Data;

namespace PlaywrightTests.WordPressApi.Tests;

[TestFixture]
[Order(1)]
[NonParallelizable]
public class CrudTests : ApiTestBase
{
    private int _createdPostId;

    // ───────────── CREATE ─────────────

    [Test, Order(1)]
    public async Task Create_ShouldCreateNewPost()
    {
        // Temporary logging diagnostics

        Console.WriteLine("TEST 1: Console output");

        TestContext.Out.WriteLine("TEST 2: NUnit output");

        TestContext.Progress.WriteLine("TEST 3: NUnit progress");

        TestContext.Progress.WriteLine(
            $"Logger enabled: {Logger.IsEnabled(LogLevel.Information)}");

        Logger.LogInformation("TEST 4: Logger information");

        Logger.LogWarning("TEST 5: Logger warning");

        Logger.LogError("TEST 6: Logger error");

        // Arrange
        var postData = PostTestData.ValidPost();

        // Act
        var response = await PostsApi.CreatePostAsync(postData);

        // Assert
        PostsApi.ShouldHaveStatus(response, 201);

        _createdPostId = await PostsApi.GetPostIdAsync(response);

        await PostsApi.ShouldHaveValidDateAsync(response);

        await PostsApi.ShouldHavePostTitleAsync(
            response, postData.Title!);

        await PostsApi.ShouldHavePostStatusAsync(
            response, postData.Status!);

        Logger.LogInformation(
            "Created post ID: {PostId}", _createdPostId);
    }

    // ───────────── READ ─────────────

    [Test, Order(2)]
    public async Task Read_ShouldGetAllPosts()
    {
        // Act
        var response =
            await AnonymousPostsApi.GetAllPostsAsync();

        // Assert
        await AnonymousPostsApi.ShouldBeSuccessfulAsync(response);

        await AnonymousPostsApi
            .ShouldHaveFirstPostRequiredFieldsAsync(response);
    }

    [Test, Order(3)]
    public async Task Read_ShouldGetPostById()
    {
        // Arrange
        Assume.That(
            _createdPostId,
            Is.Not.Zero,
            "No post created");

        // Act
        var response =
            await AnonymousPostsApi.GetPostByIdAsync(
                _createdPostId);

        // Assert
        await AnonymousPostsApi.ShouldBeSuccessfulAsync(response);

        await AnonymousPostsApi.ShouldHavePostIdAsync(
            response, _createdPostId);

        await AnonymousPostsApi.ShouldHaveRequiredFieldsAsync(
            response);
    }

    // ───────────── UPDATE ─────────────

    [Test, Order(4)]
    public async Task Update_ShouldUpdateExistingPost()
    {
        // Arrange
        Assume.That(
            _createdPostId,
            Is.Not.Zero,
            "No post created to update");

        var updateData = PostTestData.UpdatedPost();

        // Act
        var response = await PostsApi.UpdatePostAsync(
            _createdPostId, updateData);

        // Assert
        await PostsApi.ShouldBeSuccessfulAsync(response);

        await PostsApi.ShouldHavePostIdAsync(
            response, _createdPostId);

        await PostsApi.ShouldHavePostTitleAsync(
            response, updateData.Title!);

        await PostsApi.ShouldHavePostContentContainingAsync(
            response, updateData.Content!);
    }

    // ───────────── PATCH ─────────────

    [Test, Order(5)]
    public async Task Patch_ShouldPartiallyUpdatePost()
    {
        // Arrange
        Assume.That(
            _createdPostId,
            Is.Not.Zero,
            "No post created to patch");

        var patchData = PostTestData.PatchedPost();

        // Act
        var response = await PostsApi.PatchPostAsync(
            _createdPostId, patchData);

        // Assert
        await PostsApi.ShouldBeSuccessfulAsync(response);

        await PostsApi.ShouldHavePostTitleAsync(
            response, patchData.Title!);
    }

    // ───────────── DELETE ─────────────

    [Test, Order(6)]
    public async Task Delete_ShouldDeletePost()
    {
        // Arrange
        Assume.That(
            _createdPostId,
            Is.Not.Zero,
            "No post created to delete");

        // Act
        var response = await PostsApi.DeletePostAsync(
            _createdPostId);

        // Assert
        await PostsApi.ShouldBeSuccessfulAsync(response);

        await PostsApi.ShouldBeDeletedAsync(response);

        // Verify that the deleted post is unavailable
        var getResponse =
            await AnonymousPostsApi.GetPostByIdAsync(
                _createdPostId);

        AnonymousPostsApi.ShouldHaveStatus(getResponse, 404);

        Logger.LogInformation(
            "Post {PostId} successfully deleted",
            _createdPostId);

        _createdPostId = 0;
    }

    // ───────────── ERROR RESPONSES ─────────────

    [Test, Order(7)]
    public async Task Error_ShouldReturn404ForNonExistentPost()
    {
        // Arrange
        const int nonExistentPostId = 999999;

        // Act
        var response =
            await AnonymousPostsApi.GetPostByIdAsync(
                nonExistentPostId);

        // Assert
        AnonymousPostsApi.ShouldHaveStatus(response, 404);

        await AnonymousPostsApi.ShouldHaveErrorCodeFieldAsync(
            response);
    }

    [Test, Order(8)]
    public async Task Error_ShouldReturn401ForUnauthorizedCreate()
    {
        // Arrange
        var postData = PostTestData.UnauthorizedPost();

        // Act
        var response =
            await AnonymousPostsApi.CreatePostAsync(postData);

        // Assert
        AnonymousPostsApi.ShouldHaveStatus(response, 401);
    }

    // ───────────── FILTERING ─────────────

    [Test, Order(9)]
    public async Task Filtering_ShouldFilterPostsByStatus()
    {
        // Arrange
        const string status = "publish";

        // Act
        var response =
            await AnonymousPostsApi.GetPostsByStatusAsync(
                status);

        // Assert
        await AnonymousPostsApi.ShouldBeSuccessfulAsync(response);

        await AnonymousPostsApi.ShouldHaveAllPostsWithStatusAsync(
            response, status);
    }

    // ───────────── PAGINATION ─────────────

    [Test, Order(10)]
    public async Task Pagination_ShouldRespectPerPage()
    {
        // Arrange
        const int perPage = 5;

        // Act
        var response =
            await AnonymousPostsApi.GetPostsByPageSizeAsync(
                perPage);

        // Assert
        await AnonymousPostsApi.ShouldBeSuccessfulAsync(response);

        await AnonymousPostsApi.ShouldHaveMaxItemsAsync(
            response, perPage);
    }

    // ───────────── CLEANUP ─────────────

    [OneTimeTearDown]
    public async Task CleanupAsync()
    {
        if (_createdPostId == 0)
            return;

        Logger.LogInformation(
            "Cleanup: deleting post {PostId}",
            _createdPostId);

        var response = await PostsApi.DeletePostAsync(
            _createdPostId);

        if (response.Ok || response.Status == 404)
        {
            Logger.LogInformation(
                "Cleanup completed for post {PostId}",
                _createdPostId);

            _createdPostId = 0;
        }
        else
        {
            Logger.LogWarning(
                "Cleanup failed for post {PostId}. HTTP status: {Status}",
                _createdPostId,
                response.Status);
        }
    }
}