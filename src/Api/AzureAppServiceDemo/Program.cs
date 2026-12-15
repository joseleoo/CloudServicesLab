var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", (IHostEnvironment environment) => Results.Ok(new
{
    message = "Azure App Service demo is running",
    environment = environment.EnvironmentName,
    timestampUtc = DateTime.UtcNow
}));

app.MapGet("/health", () => Results.Ok(new
{
    status = "Healthy",
    timestampUtc = DateTime.UtcNow
}));

app.Run();
