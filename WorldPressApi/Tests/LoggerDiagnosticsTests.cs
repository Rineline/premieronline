// using Microsoft.Extensions.Logging;
// using NUnit.Framework;
// using PlaywrightTests.Utils;

// namespace PlaywrightTests.WordPressApi.Tests;

// [TestFixture]
// public class LoggerDiagnosticsTests
// {
//     [Test]
//     public async Task ShouldDisplayLogs()
//     {
//         var logger = TestLogger.For<LoggerDiagnosticsTests>();

//         TestContext.Progress.WriteLine(
//             "START: Logger diagnostics");

//         TestContext.Progress.WriteLine(
//             $"Logger enabled: {logger.IsEnabled(LogLevel.Information)}");

//         logger.LogDebug("TEST: Debug");
//         logger.LogInformation("TEST: Information");
//         logger.LogWarning("TEST: Warning");
//         logger.LogError("TEST: Error");

//         await Task.Delay(1000);

//         TestContext.Progress.WriteLine(
//             "END: Logger diagnostics");
//     }
// }