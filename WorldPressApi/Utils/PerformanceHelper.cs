using System.Diagnostics;

namespace PlaywrightTests.WordPressApi.Utils;

public static class PerformanceHelper
{
    public static async Task<(T Result, long Ms)> Measure<T>(
        Func<Task<T>> action)
    {
        var stopwatch = Stopwatch.StartNew();

        try
        {
            var result = await action();

            stopwatch.Stop();

            return (result, stopwatch.ElapsedMilliseconds);
        }
        finally
        {
            stopwatch.Stop();
        }
    }
}