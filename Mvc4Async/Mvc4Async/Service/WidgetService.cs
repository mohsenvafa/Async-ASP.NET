using Mvc4Async.Models;
using Newtonsoft.Json;
using Microsoft.Extensions.Configuration;

namespace Mvc4Async.Service;

public class WidgetService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;

    public WidgetService(IHttpClientFactory httpClientFactory, IConfiguration configuration)
    {
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
    }

    public async Task<List<Widget>> GetWidgetsAsync(CancellationToken cancelToken = default)
    {
        var httpClient = _httpClientFactory.CreateClient("WidgetService");
        var uri = Util.GetServiceUri(_configuration, "widgets");
        var response = await httpClient.GetAsync(uri, cancelToken);
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync(cancelToken);
        return JsonConvert.DeserializeObject<List<Widget>>(content) ?? new List<Widget>();
    }

    public List<Widget> GetWidgets()
    {
        var httpClient = _httpClientFactory.CreateClient("WidgetService");
        var uri = Util.GetServiceUri(_configuration, "widgets");
        var response = httpClient.GetAsync(uri).Result;
        response.EnsureSuccessStatusCode();
        var content = response.Content.ReadAsStringAsync().Result;
        return JsonConvert.DeserializeObject<List<Widget>>(content) ?? new List<Widget>();
    }
}