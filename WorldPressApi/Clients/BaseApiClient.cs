using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace PlaywrightTests.WordPressApi.Clients;

public abstract class BaseApiClient
{
    protected readonly IAPIRequestContext Api;
    protected readonly ILogger Logger;

    protected BaseApiClient(
        IAPIRequestContext api,
        ILogger logger)
    {
        Api = api;
        Logger = logger;
    }

    // ───────────── GET ─────────────

    protected Task<IAPIResponse> GetAsync(string endpoint)
        => ExecuteAsync(
            "GET",
            endpoint,
            () => Api.GetAsync(endpoint, new()
            {
                FailOnStatusCode = false
            }));

    // ───────────── POST ─────────────

    protected Task<IAPIResponse> PostAsync(
        string endpoint,
        object data)
        => ExecuteAsync(
            "POST",
            endpoint,
            () => Api.PostAsync(endpoint, new()
            {
                DataObject = data,
                FailOnStatusCode = false
            }));

    // ───────────── PUT ─────────────

    protected Task<IAPIResponse> PutAsync(
        string endpoint,
        object data)
        => ExecuteAsync(
            "PUT",
            endpoint,
            () => Api.PutAsync(endpoint, new()
            {
                DataObject = data,
                FailOnStatusCode = false
            }));

    // ───────────── PATCH ─────────────

    protected Task<IAPIResponse> PatchAsync(
        string endpoint,
        object data)
        => ExecuteAsync(
            "PATCH",
            endpoint,
            () => Api.PatchAsync(endpoint, new()
            {
                DataObject = data,
                FailOnStatusCode = false
            }));

    // ───────────── DELETE ─────────────

    protected Task<IAPIResponse> DeleteAsync(string endpoint)
        => ExecuteAsync(
            "DELETE",
            endpoint,
            () => Api.DeleteAsync(endpoint, new()
            {
                FailOnStatusCode = false
            }));

    // ───────────── EXECUTION ─────────────

    private async Task<IAPIResponse> ExecuteAsync(
        string method,
        string endpoint,
        Func<Task<IAPIResponse>> action)
    {
        Logger.LogInformation(
            "{Method} -> '{Endpoint}'",
            method, endpoint);

        try
        {
            var response = await action();

            Logger.LogInformation(
                "{Method} '{Endpoint}' -> Status: {Status}",
                method, endpoint, response.Status);

            return response;
        }
        catch (Exception ex)
        {
            Logger.LogError(
                ex,
                "{Method} FAILED -> '{Endpoint}'",
                method, endpoint);

            throw;
        }
    }

    // ───────────── RESPONSE / JSON ─────────────

    protected async Task<JsonElement> GetJsonAsync(
        IAPIResponse response)
    {
        Logger.LogDebug(
            "Read JSON response -> '{Url}'",
            response.Url);

        try
        {
            return await response.JsonAsync()
                ?? throw new InvalidOperationException(
                    "Response does not contain JSON.");
        }
        catch (Exception ex)
        {
            Logger.LogError(
                ex,
                "Read JSON FAILED -> '{Url}'",
                response.Url);

            throw;
        }
    }

    // ───────────── STATUS ASSERTIONS ─────────────

    public async Task ShouldBeSuccessfulAsync(
        IAPIResponse response)
    {
        Logger.LogInformation(
            "Expect successful response -> '{Url}'",
            response.Url);

        await Expect(response).ToBeOKAsync();
    }

    public async Task ShouldBeUnsuccessfulAsync(
        IAPIResponse response)
    {
        Logger.LogInformation(
            "Expect unsuccessful response -> '{Url}'",
            response.Url);

        await Expect(response).Not.ToBeOKAsync();
    }

    public void ShouldHaveStatus(
        IAPIResponse response,
        int expectedStatus)
    {
        Logger.LogInformation(
            "Expect HTTP status -> {Expected}; Actual: {Actual}",
            expectedStatus, response.Status);

        Assert.That(
            response.Status,
            Is.EqualTo(expectedStatus),
            $"Unexpected HTTP status for '{response.Url}'");
    }

    // ───────────── JSON ASSERTIONS ─────────────

    protected void ShouldHaveField(
        JsonElement body,
        string field)
    {
        Logger.LogInformation(
            "Expect JSON field -> '{Field}'",
            field);

        Assert.That(
            body.ValueKind,
            Is.EqualTo(JsonValueKind.Object),
            "Expected a JSON object");

        Assert.That(
            body.TryGetProperty(field, out _),
            Is.True,
            $"JSON field '{field}' is missing");
    }

    protected void ShouldHaveFields(
        JsonElement body,
        params string[] fields)
    {
        Logger.LogInformation(
            "Expect JSON fields -> {Fields}",
            string.Join(", ", fields));

        Assert.That(
            body.ValueKind,
            Is.EqualTo(JsonValueKind.Object),
            "Expected a JSON object");

        Assert.Multiple(() =>
        {
            foreach (var field in fields)
            {
                ShouldHaveField(body, field);
            }
        });
    }
    protected void ShouldHaveStringValue(
        JsonElement body,
        string field,
        string expected)
    {
        ShouldHaveField(body, field);

        var property = body.GetProperty(field);

        Assert.That(
            property.ValueKind,
            Is.EqualTo(JsonValueKind.String),
            $"Field '{field}' is not a string");

        Logger.LogInformation(
            "Expect string value -> '{Field}'",
            field);

        Assert.That(
            property.GetString(),
            Is.EqualTo(expected),
            $"Unexpected value of '{field}'");
    }

    protected void ShouldHaveStringContaining(
        JsonElement body,
        string field,
        string expected)
    {
        ShouldHaveField(body, field);

        var property = body.GetProperty(field);

        Assert.That(
            property.ValueKind,
            Is.EqualTo(JsonValueKind.String),
            $"Field '{field}' is not a string");

        Logger.LogInformation(
            "Expect string containing -> '{Field}'",
            field);

        Assert.That(
            property.GetString(),
            Does.Contain(expected),
            $"Unexpected content of '{field}'");
    }
    protected void ShouldHaveIntValue(
        JsonElement body,
        string field,
        int expected)
    {
        ShouldHaveField(body, field);

        var property = body.GetProperty(field);

        Assert.That(
            property.ValueKind,
            Is.EqualTo(JsonValueKind.Number),
            $"Field '{field}' is not a number");

        Assert.That(
            property.TryGetInt32(out var actual),
            Is.True,
            $"Field '{field}' is not a valid Int32");

        Logger.LogInformation(
            "Expect integer value -> '{Field}'",
            field);

        Assert.That(
            actual,
            Is.EqualTo(expected),
            $"Unexpected value of '{field}'");
    }

    protected void ShouldHaveBooleanValue(
        JsonElement body,
        string field,
        bool expected)
    {
        ShouldHaveField(body, field);

        var property = body.GetProperty(field);

        Logger.LogInformation(
            "Expect boolean value -> '{Field}'",
            field);

        Assert.That(
            property.ValueKind,
            Is.EqualTo(expected
                ? JsonValueKind.True
                : JsonValueKind.False),
            $"Unexpected boolean value of '{field}'");
    }

    // ───────────── COLLECTION ASSERTIONS ─────────────

    protected void ShouldBeArray(JsonElement body)
    {
        Logger.LogInformation("Expect JSON array");

        Assert.That(
            body.ValueKind,
            Is.EqualTo(JsonValueKind.Array),
            "Expected a JSON array");
    }

    protected void ShouldBeNotEmptyArray(JsonElement body)
    {
        ShouldBeArray(body);

        Logger.LogInformation("Expect non-empty JSON array");

        Assert.That(
            body.GetArrayLength(),
            Is.GreaterThan(0),
            "JSON array is empty");
    }

    public async Task ShouldHaveMaxItemsAsync(
        IAPIResponse response,
        int maxItems)
    {
        var body = await GetJsonAsync(response);

        ShouldBeArray(body);

        Logger.LogInformation(
            "Expect maximum {Max} items; Actual: {Actual}",
            maxItems, body.GetArrayLength());

        Assert.That(
            body.GetArrayLength(),
            Is.LessThanOrEqualTo(maxItems),
            "JSON array contains too many items");
    }

    // ───────────── ERROR RESPONSE ASSERTIONS ─────────────

    public async Task ShouldHaveErrorCodeAsync(
        IAPIResponse response,
        string expectedCode)
    {
        Logger.LogInformation(
            "Expect error code -> '{Code}'",
            expectedCode);

        var body = await GetJsonAsync(response);

        ShouldHaveStringValue(body, "code", expectedCode);
    }

    public async Task ShouldHaveErrorCodeFieldAsync(
        IAPIResponse response)
    {
        var body = await GetJsonAsync(response);

        ShouldHaveField(body, "code");
    }
}