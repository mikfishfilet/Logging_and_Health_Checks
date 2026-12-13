using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddConsole();

var app = builder.Build();

const string AppVersion = "1.0.0";

var logDirectory = Path.Combine(app.Environment.ContentRootPath, "logs");
Directory.CreateDirectory(logDirectory);

var logFile = Path.Combine(logDirectory, "app.log");

app.Use(async (context, next) =>
{
    await next();

    var logEntry =
        $"{DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} UTC | " +
        $"Path: {context.Request.Path} | " +
        $"Status: {context.Response.StatusCode}";

    await File.AppendAllTextAsync(
        logFile,
        logEntry + Environment.NewLine
    );

    Console.WriteLine(logEntry);
});

app.MapGet("/health", () =>
{
    var drive = new DriveInfo(Path.GetPathRoot(
        app.Environment.ContentRootPath)!);

    var healthInfo = new
    {
        status = "Healthy",
        appVersion = AppVersion,
        timestamp = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ"),
        diskFreeSpace = $"{drive.AvailableFreeSpace / (1024 * 1024 * 1024.0):F2} GB"
    };

    return Results.Json(healthInfo);
});

app.MapGet("/", () => "OpsDemo application is running!");

app.Run();