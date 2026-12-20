using System.Reflection;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// App Service sets WEBSITE_SLOT_NAME for slots ("Production", "dev", "qa")
var slot = Environment.GetEnvironmentVariable("WEBSITE_HOSTNAME") ?? "local";
//var version = Environment.GetEnvironmentVariable("APP_VERSION") ?? "unknown";
var info = typeof(Program).Assembly
    .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion ?? "unknown";
var parts = info.Split('+');
var version = parts.Length > 1
    ? $"{parts[0]} ({parts[1][..Math.Min(7, parts[1].Length)]})"
    : parts[0];
    
app.MapGet("/", () => Results.Content($$"""
<!doctype html>
<html>
<head><meta charset="utf-8"><title>Slot Demo</title></head>
<body style="font-family:Segoe UI,sans-serif;margin:3rem">
  <h1>Hello from App Service</h1>
  <p><b>Slot:</b> {{slot}}</p>
  <p><b>Version:</b> {{version}}</p>
  <p><b>Server time (UTC):</b> {{DateTime.UtcNow:u}}</p>
</body>
</html>
""", "text/html"));

app.MapGet("/health", () => Results.Ok(new { status = "healthy", slot, version }));

app.Run();
