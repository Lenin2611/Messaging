using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);

// this enables the Microsoft.Extensions.Configuration.UserSecrets NuGet package functionality.
builder.Configuration.AddUserSecrets<Program>();

// Add services to the container.
builder.Services.AddHealthChecks();
builder.Services.AddReverseProxy().LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

var spaDist = Path.Combine(
    builder.Environment.ContentRootPath,
    "MessagingApp",
    "dist",
    "MessagingApp",
    "browser"
);

// Log so you can see the folder at runtime if needed
Console.WriteLine($"SPA dist: {spaDist}");

var angularDevFileOptions = new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(spaDist),
};

// Serve static Angular assets
app.UseStaticFiles(angularDevFileOptions);

// Map reverse proxy (for /api or other backends)
app.MapReverseProxy();

// Fallback: any unmatched route goes to Angular index.html
app.MapFallbackToFile("index.html", angularDevFileOptions)
    .Add(x => ((RouteEndpointBuilder)x).Order = 0);

app.Run();
