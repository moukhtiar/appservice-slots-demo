var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// App Service sets WEBSITE_SLOT_NAME for slots ("Production", "dev", "qa")
var slot = Environment.GetEnvironmentVariable("WEBSITE_SLOT_NAME") ?? "local";
var version = Environment.GetEnvironmentVariable("APP_VERSION") ?? "unknown";

app.MapGet("/", () => Results.Content($$"""
<!doctype html>
<html>
<head><meta charset="utf-8"><title>AZ-400 Demo</title></head>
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
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var host = Environment.GetEnvironmentVariable("WEBSITE_HOSTNAME") ?? "local";
var info = typeof(Program).Assembly
    .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion ?? "unknown";
var parts = info.Split('+');
var version = parts.Length > 1
    ? $"{parts[0]} ({parts[1][..Math.Min(7, parts[1].Length)]})"
    : parts[0];

// The host name belongs to the slot, so it stays correct after a swap.
var (slot, color) =
    host.Contains("-qa-") ? ("QA", "#f59e0b") :
    host.Contains("-dev-") ? ("DEV", "#2563eb") :
    host == "local" ? ("LOCAL", "#6b7280") :
    ("PRODUCTION", "#16a34a");

app.MapGet("/", () => Results.Content($$"""
<!doctype html>
<html lang="en">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<title>{{slot}} - App Service Demo</title>
</head>
<body style="font-family:Segoe UI,sans-serif;margin:3rem">
  <h1>Hello from App Service</h1>
  <p><span style="background:{{color}};color:#fff;padding:6px 16px;border-radius:6px;font-weight:700;font-size:20px">{{slot}} SLOT</span></p>
  <p><b>Host:</b> {{host}}</p>
  <p><b>Version:</b> {{version}}</p>
  <p><b>Server time (UTC):</b> {{DateTime.UtcNow:u}}</p>
</body>
</html>
""", "text/html"));

app.MapGet("/health", () => Results.Ok(new { status = "healthy", slot, host, version }));

app.Run();