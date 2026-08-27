using WebAPIpgw.Utility;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Enable detailed error messages (equivalent to IncludeErrorDetailPolicy.Always in old Web API)
builder.Services.AddProblemDetails();

var app = builder.Build();

// Initialize Util with configuration values
var delayMin = app.Configuration.GetValue<int>("DelayMin", 500);
var delayMax = app.Configuration.GetValue<int>("DelayMax", 1500);
Util.Initialize(delayMin, delayMax);

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
