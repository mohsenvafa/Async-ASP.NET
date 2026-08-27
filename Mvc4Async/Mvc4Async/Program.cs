var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Configure HttpClient with base address
builder.Services.AddHttpClient("WidgetService", client =>
{
    var baseAddress = builder.Configuration.GetValue<string>("WidgetServiceURI") ?? "http://localhost:5000/";
    client.BaseAddress = new Uri(baseAddress);
});

// Set DefaultConnectionLimit (equivalent to ServicePointManager)
System.Net.ServicePointManager.DefaultConnectionLimit = int.MaxValue;

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Gizmos}/{id?}");

app.Run();
