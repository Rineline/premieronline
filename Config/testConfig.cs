using DotNetEnv;
 
namespace PlaywrightTests.Config;
 
public static class TestConfig
{
    public static string EnvName { get; }
 
    static TestConfig()
    {
        EnvName = Environment.GetEnvironmentVariable("TEST_ENV") ?? "prod";

        LoadLocalEnvironment($".env.{EnvName}");
    }
 
    internal static void LoadLocalEnvironment(string name)
    {
        for (var dir = new DirectoryInfo(Directory.GetCurrentDirectory()); dir != null; dir = dir.Parent)
        {
            var path = Path.Combine(dir.FullName, name);
            if (!File.Exists(path)) continue;
            Env.NoClobber().Load(path);
            break;
        }
    }

    public static string BaseUrl => Get("BASE_URL");
 
    private static string Get(string key) =>
        Environment.GetEnvironmentVariable(key)
        ?? throw new InvalidOperationException(
            $"Змінна '{key}' не  '{EnvName}'. Пее .env.{EnvName}");
}
