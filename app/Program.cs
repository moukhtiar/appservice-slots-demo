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
// Matching on "-dev-" anywhere would also hit the app name itself (webapp-devops-dev-001).
const string AppName = "webapp-devops-dev-001";
var rest = host.StartsWith(AppName, StringComparison.OrdinalIgnoreCase) ? host[AppName.Length..] : host;
var slot =
    host == "local" ? "LOCAL" :
    rest.StartsWith("-qa-", StringComparison.OrdinalIgnoreCase) ? "QA" :
    rest.StartsWith("-dev-", StringComparison.OrdinalIgnoreCase) ? "DEV" :
    "PRODUCTION";

const string MuktarUrl = "https://www.linkedin.com/in/muktar-mo/";

string Link(string name, string url) =>
    $"<a href=\"{url}\" target=\"_blank\" rel=\"noopener\">{name}</a>";
var muktar = Link("Muktar Mohamed", MuktarUrl);

string Page(string title, string active, string body) => $$"""
<!doctype html>
<html lang="en">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<title>{{title}} | CloudSec</title>
<style>
  :root { --fb:#1877f2; --bg:#f0f2f5; --card:#fff; --text:#050505; --muted:#65676b; --line:#ced0d4; --hover:#e4e6eb; }
  * { box-sizing:border-box; }
  body { margin:0; background:var(--bg); color:var(--text);
         font-family:Segoe UI,Helvetica,Arial,sans-serif; font-size:15px; }
  a { color:var(--fb); text-decoration:none; }
  a:hover { text-decoration:underline; }
  .top { position:sticky; top:0; z-index:10; background:var(--card); height:56px; display:flex; align-items:center;
         justify-content:space-between; padding:0 16px; box-shadow:0 2px 4px rgba(0,0,0,.12); }
  .logo { font-size:30px; font-weight:800; color:var(--fb); letter-spacing:-1px; }
  .logo:hover { text-decoration:none; }
  .search { background:var(--bg); border-radius:999px; padding:9px 16px; width:240px; color:var(--muted); font-size:14px; margin-left:10px; }
  .tabs { display:flex; gap:6px; }
  .tabs a { color:var(--muted); font-weight:600; padding:16px 34px; border-bottom:3px solid transparent; border-radius:6px 6px 0 0; }
  .tabs a:hover { background:var(--hover); text-decoration:none; }
  .tabs a.on { color:var(--fb); border-bottom-color:var(--fb); }
  .me { display:flex; align-items:center; gap:8px; font-weight:600; }
  .dot { width:40px; height:40px; border-radius:50%; background:var(--hover); display:grid; place-items:center; font-size:18px; }
  .layout { display:grid; grid-template-columns:280px minmax(0,680px) 300px; gap:20px; justify-content:center; padding:20px 16px; }
  .side a { display:flex; align-items:center; gap:12px; padding:10px; border-radius:8px; color:var(--text); font-weight:600; }
  .side a:hover { background:var(--hover); text-decoration:none; }
  .side a.on { background:#e7f3ff; color:var(--fb); }
  .ico { width:34px; height:34px; border-radius:50%; background:var(--fb); color:#fff; display:grid; place-items:center; font-size:16px; }
  .card { background:var(--card); border-radius:8px; box-shadow:0 1px 2px rgba(0,0,0,.2); padding:16px; margin-bottom:16px; }
  .card h2 { margin:0 0 10px; font-size:20px; }
  .card h3 { margin:0 0 10px; font-size:17px; color:var(--muted); font-weight:600; }
  .cover { height:150px; border-radius:8px 8px 0 0; margin:-16px -16px 14px;
           background:linear-gradient(135deg,#1877f2,#42b72a); }
  .composer { display:flex; gap:10px; align-items:center; }
  .composer .fake { flex:1; background:var(--bg); border-radius:999px; padding:11px 16px; color:var(--muted); }
  .avatar { width:40px; height:40px; border-radius:50%; flex:none; display:grid; place-items:center; color:#fff; font-weight:700;
            background:linear-gradient(135deg,#1877f2,#8b5cf6); }
  .avatar.green { background:linear-gradient(135deg,#42b72a,#1877f2); }
  .head { display:flex; gap:10px; align-items:center; margin-bottom:10px; }
  .head b { display:block; }
  .head small { color:var(--muted); }
  .badge { display:inline-block; background:#e7f3ff; color:var(--fb); border-radius:6px; padding:2px 8px; font-size:13px; font-weight:600; }
  .counts { display:flex; justify-content:space-between; color:var(--muted); font-size:14px; padding:10px 0 8px; border-bottom:1px solid var(--line); }
  .actions { display:flex; padding-top:4px; }
  .actions span { flex:1; text-align:center; color:var(--muted); font-weight:600; padding:8px; border-radius:6px; }
  .actions span:hover { background:var(--hover); }
  .row { display:flex; align-items:center; gap:10px; padding:8px 0; }
  .meta { color:var(--muted); font-size:13px; word-break:break-all; }
  footer { max-width:1300px; margin:0 auto; padding:0 16px 30px; color:var(--muted); font-size:13px; text-align:center; }
  @media (max-width:1000px) { .layout { grid-template-columns:minmax(0,1fr); } .side, .rail { display:none; }
    .tabs a { padding:16px 14px; } .search { display:none; } }
</style>
</head>
<body>
<div class="top">
  <div style="display:flex;align-items:center"><a class="logo" href="/">cloudsec</a><div class="search">Search CloudSec</div></div>
  <div class="tabs">
    <a href="/" class="{{(active == "home" ? "on" : "")}}">Home</a>
    <a href="/about" class="{{(active == "about" ? "on" : "")}}">About</a>
    <a href="/contact" class="{{(active == "contact" ? "on" : "")}}">Contact</a>
  </div>
  <div class="me"><div class="dot">&#128276;</div><div class="avatar">CS</div></div>
</div>
<div class="layout">
  <div class="side">
    <a href="/" class="{{(active == "home" ? "on" : "")}}"><span class="ico">&#127968;</span>News Feed</a>
    <a href="/about" class="{{(active == "about" ? "on" : "")}}"><span class="ico">&#9432;</span>About CloudSec</a>
    <a href="/contact" class="{{(active == "contact" ? "on" : "")}}"><span class="ico">&#128172;</span>Contact</a>
    <a href="/health"><span class="ico">&#10084;</span>Health check</a>
  </div>
  <main>
{{body}}
  </main>
  <div class="rail">
    <div class="card">
      <h3>Contributor</h3>
      <div class="row"><div class="avatar">MM</div><b>{{muktar}}</b></div>
    </div>
    <div class="card">
      <h3>Deployment</h3>
      <span class="badge">{{slot}} SLOT</span>
      <div class="meta" style="margin-top:8px">Host: {{host}}</div>
      <div class="meta" style="margin-top:6px">Version: {{version}}</div>
    </div>
  </div>
</div>
<footer>&copy; 2026 CloudSec &middot; Contributor: {{muktar}}</footer>
</body>
</html>
""";

string Post(string initials, string cls, string author, string when, string text) => $"""
<div class="card">
  <div class="head"><div class="avatar {cls}">{initials}</div><div><b>{author}</b><small>{when} &middot; Public</small></div></div>
  <div>{text}</div>
  <div class="counts"><span>&#128077; &#10084; 24</span><span>6 comments &middot; 3 shares</span></div>
  <div class="actions"><span>&#128077; Like</span><span>&#128172; Comment</span><span>&#8618; Share</span></div>
</div>
""";

app.MapGet("/", () => Results.Content(Page("News Feed", "home", $"""
<div class="card">
  <div class="cover"></div>
  <h2>CloudSec</h2>
  <div class="meta" style="word-break:normal">Secure cloud delivery on Azure, built and released by a GitHub Actions pipeline.</div>
</div>
<div class="card composer"><div class="avatar">CS</div><div class="fake">What's deploying today?</div></div>
{Post("MM", "", muktar, "Just now", "Pushed to the <b>dev</b> branch and the pipeline built and deployed the app to the dev slot. &#128640;")}
{Post("CS", "green", "CloudSec", "1 hour ago", "Slots let dev, qa and production run the same app. A swap promotes a tested build to production.")}
{Post("CS", "", "CloudSec", "Yesterday", "Hosted on Azure App Service, with sign-in to Azure handled by a managed identity.")}
"""), "text/html"));

app.MapGet("/about", () => Results.Content(Page("About", "about", $"""
<div class="card">
  <div class="cover"></div>
  <h2>About CloudSec</h2>
  <p>CloudSec is a demo project showing a GitHub Actions pipeline that deploys one app to three Azure App Service slots.</p>
  <h3>Contributions</h3>
  <div class="row"><div class="avatar">MM</div><b>{muktar}</b></div>
</div>
"""), "text/html"));

app.MapGet("/contact", () => Results.Content(Page("Contact", "contact", $"""
<div class="card">
  <h2>Contact</h2>
  <p>Reach the CloudSec team on LinkedIn:</p>
  <div class="row"><div class="avatar">MM</div><b>{muktar}</b></div>
</div>
"""), "text/html"));

app.MapGet("/health", () => Results.Ok(new { status = "healthy", slot, host, version }));

app.Run();