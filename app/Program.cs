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

// Slot host names look like <app>-<slot>-<hash>.azurewebsites.net, production is <app>-<hash>.
// The host name belongs to the slot, so the badge stays correct after a swap.
const string AppName = "webapp-devops-dev-001";
var rest = host.StartsWith(AppName, StringComparison.OrdinalIgnoreCase) ? host[AppName.Length..] : host;
var (slot, color) =
    host == "local" ? ("LOCAL", "#6b7280") :
    rest.StartsWith("-qa-", StringComparison.OrdinalIgnoreCase) ? ("QA", "#f59e0b") :
    rest.StartsWith("-dev-", StringComparison.OrdinalIgnoreCase) ? ("DEV", "#2563eb") :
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