using Microsoft.Extensions.Configuration;

namespace Mvc4Async.Service;

public static class Util
{
    public static string GetRootUri(IConfiguration configuration)
    {
        return configuration.GetValue<string>("WidgetServiceURI") ?? "http://localhost:5000/";
    }

    public static string GetServiceUri(IConfiguration configuration, string srv)
    {
        return GetRootUri(configuration) + "api/" + srv;
    }
}