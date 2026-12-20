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

string Page(string title, string body) => $$"""
<!doctype html>
<html>
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<title>{{title}} - AZ-400 Demo</title>
<style>
  body { margin:0; font-family:"Helvetica Neue",Helvetica,Arial,sans-serif; color:#333; font-size:14px; }
  nav { background:#222; padding:0 15px; display:flex; align-items:center; height:50px; }
  nav .brand { color:#9d9d9d; font-size:18px; margin-right:30px; text-decoration:none; }
  nav a { color:#9d9d9d; text-decoration:none; margin-right:25px; font-size:13px; }
  nav a:hover { color:#fff; }
  .wrap { max-width:1000px; margin:0 auto; padding:0 15px; }
  .jumbo { background:#eee; padding:48px 60px; margin:0 0 30px; }
  .jumbo h1 { font-size:56px; font-weight:300; margin:0 0 10px; line-height:1.1; }
  .jumbo p { font-size:21px; font-weight:300; margin:0 0 20px; }
  .btn { display:inline-block; background:#428bca; color:#fff; padding:12px 20px; border-radius:6px;
         text-decoration:none; font-size:18px; }
  .btn-sm { display:inline-block; border:1px solid #ccc; color:#333; padding:5px 12px; border-radius:3px;
            text-decoration:none; font-size:13px; }
  .cols { display:flex; gap:30px; flex-wrap:wrap; }
  .cols div { flex:1; min-width:240px; }
  .cols h2 { font-size:30px; font-weight:400; margin:0 0 10px; }
  footer { border-top:1px solid #eee; margin-top:30px; padding:20px 0; font-size:13px; }
</style>
</head>
<body>
<nav>
  <a class="brand" href="/">Application name</a>
  <a href="/">Home</a><a href="/about">About</a><a href="/contact">Contact</a>
</nav>
<div class="wrap">
{{body}}
<footer>&copy; 2026 - My ASP.NET Application &nbsp;|&nbsp; Host: {{host}} &nbsp;|&nbsp; Version: {{version}}</footer>
</div>
</body>
</html>
""";

app.MapGet("/", () => Results.Content(Page("Home", """
<div class="jumbo">
  <h1>I deployed an app from GitHub to an Azure Web App</h1>
  <p>Built and released by a GitHub Actions pipeline</p>
  <a class="btn" href="/about">Learn more &raquo;</a>
</div>
<div class="cols">
  <div><h2>GitHub</h2><p>Every push to a branch builds the app and deploys it to its own slot.</p>
       <a class="btn-sm" href="/about">Learn more &raquo;</a></div>
  <div><h2>Slots</h2><p>dev, qa and production run the same app, and a swap promotes a tested build.</p>
       <a class="btn-sm" href="/about">Learn more &raquo;</a></div>
  <div><h2>Azure</h2><p>Hosted on App Service, with sign-in to Azure handled by a managed identity.</p>
       <a class="btn-sm" href="/about">Learn more &raquo;</a></div>
</div>
""" ), "text/html"));

app.MapGet("/about", () => Results.Content(Page("About", """
<h2>About</h2>
<p>This demo shows a GitHub Actions pipeline deploying one app to three App Service slots.</p>
"""), "text/html"));

app.MapGet("/contact", () => Results.Content(Page("Contact", """
<h2>Contact</h2>
<p>Add your name and links here.</p>
"""), "text/html"));

app.MapGet("/health", () => Results.Ok(new { status = "healthy", host, version }));

app.Run();