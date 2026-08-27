using Microsoft.AspNetCore.Mvc;
using Mvc4Async.Models;
using Mvc4Async.Filters;
using Mvc4Async.Service;

namespace Mvc4Async.Controllers;

[UseStopwatch]
[ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
public class HomeController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;

    public HomeController(IHttpClientFactory httpClientFactory, IConfiguration configuration)
    {
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
    }

    private WidgetService CreateWidgetService() => new WidgetService(_httpClientFactory, _configuration);
    private ProductService CreateProductService() => new ProductService(_httpClientFactory, _configuration);
    private GizmoService CreateGizmoService() => new GizmoService(_httpClientFactory, _configuration);
    {
    public async Task<IActionResult> PWGasync()
    {
        ViewBag.SyncType = "Asynchronous";
        var widgetService = CreateWidgetService();
        var prodService = CreateProductService();
        var gizmoService = CreateGizmoService();

            var widgetTask = widgetService.GetWidgetsAsync();
            var prodTask = prodService.GetProductsAsync();
            var gizmoTask = gizmoService.GetGizmosAsync();

            await Task.WhenAll(widgetTask, prodTask, gizmoTask);

            var pwgVM = new ProdGizWidgetVM(
               widgetTask.Result,
               prodTask.Result,
               gizmoTask.Result
               );

        return View("PWG", pwgVM);
    }

    public async Task<IActionResult> PWGtimeOut(CancellationToken cancellationToken)
    {
        ViewBag.SyncType = "Asynchronous with CancellationToken";

        var widgetService = CreateWidgetService();
        var prodService = CreateProductService();
        var gizmoService = CreateGizmoService();

            var widgetTask = widgetService.GetWidgetsAsync(cancellationToken);
            var prodTask = prodService.GetProductsAsync(cancellationToken);
            var gizmoTask = gizmoService.GetGizmosAsync(cancellationToken);

            await Task.WhenAll(widgetTask, prodTask, gizmoTask);

            var pwgVM = new ProdGizWidgetVM(
               widgetTask.Result,
               prodTask.Result,
               gizmoTask.Result
               );

        return View("PWG", pwgVM);
    }

    public IActionResult PWG()
    {
        ViewBag.SyncType = "Synchronous";
        var widgetService = CreateWidgetService();
        var prodService = CreateProductService();
        var gizmoService = CreateGizmoService();

            var pwgVM = new ProdGizWidgetVM(
                widgetService.GetWidgets(),
                prodService.GetProducts(),
                gizmoService.GetGizmos()
           );

        return View("PWG", pwgVM);
    }

    public async Task<IActionResult> WidgetsAsync()
    {
        ViewBag.SyncOrAsync = "Asynchronous";
        var widgetService = CreateWidgetService();
        return View("Widgets", await widgetService.GetWidgetsAsync());
    }

    public IActionResult Widgets()
    {
        ViewBag.SyncOrAsync = "Synchronous";
        var widgetService = CreateWidgetService();
        return View("Widgets", widgetService.GetWidgets());
    }

    public async Task<IActionResult> GizmosCancelAsync(CancellationToken cancellationToken)
    {
        ViewBag.SyncOrAsync = "Asynchronous";
        var gizmoService = CreateGizmoService();
        return View("Gizmos", await gizmoService.GetGizmosAsync(cancellationToken));
    }

    public async Task<IActionResult> GizmosAsync()
    {
        ViewBag.SyncOrAsync = "Asynchronous";
        var gizmoService = CreateGizmoService();
        return View("Gizmos", await gizmoService.GetGizmosAsync());
    }

    public IActionResult Gizmos()
    {
        ViewBag.SyncOrAsync = "Synchronous";
        var gizmoService = CreateGizmoService();
        return View("Gizmos", gizmoService.GetGizmos());
    }

    public async Task<IActionResult> ProductsAsync()
    {
        ViewBag.SyncOrAsync = "Asynchronous";
        var productsService = CreateProductService();
        return View("Products", await productsService.GetProductsAsync());
    }

    public IActionResult Products()
    {
        ViewBag.SyncOrAsync = "Synchronous";
        var prodService = CreateProductService();
        return View("Products", prodService.GetProducts());
    }
}
