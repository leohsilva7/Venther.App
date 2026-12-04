using System;
using Microsoft.Maui.Storage;

namespace Venther.App.Helpers;

public static class ApiConfig
{
    private const string BaseUrlPreferenceKey = "api_base_url";

#if DEBUG
    private const string DefaultBaseUrl = "http://localhost:5084";
    private const string DefaultSimulatorBaseUrl = "http://localhost:5185";
#else
    private const string DefaultBaseUrl = "https://venther-api-dsd3c5h4gjgzbues.brazilsouth-01.azurewebsites.net";
    private const string DefaultSimulatorBaseUrl = "https://simulador-placa-gagegre6bxgahadb.brazilsouth-01.azurewebsites.net";
#endif

    public const string ApiPath = "/api";

    public static string SimulatorBaseUrl => DefaultSimulatorBaseUrl;

    public static string BaseUrl
    {
        get
        {
            var saved = Preferences.Default.Get(BaseUrlPreferenceKey, string.Empty);
            if (string.IsNullOrWhiteSpace(saved))
                return DefaultBaseUrl;

#if !DEBUG
            if (saved.Contains("localhost", StringComparison.OrdinalIgnoreCase) ||
                saved.Contains("127.0.0.1", StringComparison.OrdinalIgnoreCase) ||
                saved.Contains("10.0.2.2", StringComparison.OrdinalIgnoreCase))
            {
                Preferences.Default.Remove(BaseUrlPreferenceKey);
                return DefaultBaseUrl;
            }
#endif
            return saved;
        }
    }

    public static void SetBaseUrl(string url)
    {
        var cleanUrl = url.Trim().TrimEnd('/');
        if (cleanUrl.EndsWith("/api", StringComparison.OrdinalIgnoreCase))
        {
            cleanUrl = cleanUrl[..^4];
        }
        Preferences.Default.Set(BaseUrlPreferenceKey, cleanUrl);
    }
}
