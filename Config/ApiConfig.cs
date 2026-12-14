using DotNetEnv;

namespace PlaywrightTests.Config;

public static class ApiConfig
{
    static ApiConfig()
    {
        Env.NoClobber().TraversePath().Load(".env.api");
    }

    public static string BaseUrl => Get("WP_BASE_URL");
    public static string Username => Get("WP_USER");
    public static string Password => Get("WP_APP_PASSWORD");

    private static string Get(string key)
    {
        var value = Environment.GetEnvironmentVariable(key);

        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidOperationException(
                $"Змінна '{key}' не задана. Перевірте .env.api");
        }

        return value;
    }
}