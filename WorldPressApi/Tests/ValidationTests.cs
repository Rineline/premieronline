using Microsoft.Extensions.Logging;
using NUnit.Framework;
using PlaywrightTests.WordPressApi.Data;

namespace PlaywrightTests.WordPressApi.Tests;

[TestFixture]
[Order(2)]
[NonParallelizable]
public class ValidationTests : ApiTestBase
{
    [Test]
    public async Task ShouldReturnErrorForInvalidStatus()
    {
        var post = PostTestData.InvalidStatusPost();

        var response = await PostsApi.CreatePostAsync(post);

        Logger.LogInformation(
            "Response body: {ResponseBody}",
            await response.TextAsync());

        PostsApi.ShouldHaveStatus(response, 400);

        await PostsApi.ShouldHaveErrorCodeAsync(
            response,
            "rest_invalid_param");
    }

    [Test]
    public async Task ShouldHandleSpecialCharactersInTitle()
    {
        var post = PostTestData.SpecialCharactersPost();

        int postId = 0;

        try
        {
            var response = await PostsApi.CreatePostAsync(post);

            await PostsApi.ShouldBeSuccessfulAsync(response);

            postId = await PostsApi.GetPostIdAsync(response);

            await PostsApi.ShouldHaveEncodedSpecialCharactersAsync(
                response);
        }
        finally
        {
            if (postId != 0)
            {
                var deleteResponse =
                    await PostsApi.DeletePostAsync(postId);

                if (!deleteResponse.Ok &&
                    deleteResponse.Status != 404)
                {
                    Logger.LogWarning(
                        "Failed to delete post {PostId}. Status: {Status}",
                        postId,
                        deleteResponse.Status);
                }
            }
        }
    }
}