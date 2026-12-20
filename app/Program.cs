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

// The host name belongs to the slot, so the label stays correct after a swap.
var slot =
    host.Contains("-qa-") ? "QA" :
    host.Contains("-dev-") ? "DEV" :
    host == "local" ? "LOCAL" : "PRODUCTION";

const string MuktarUrl = "https://www.linkedin.com/in/muktar-mo/";
const string AbasUrl = "https://www.linkedin.com/in/abasnur/";

string Link(string name, string url) =>
    $"<a href=\"{url}\" target=\"_blank\" rel=\"noopener\">{name}</a>";
var muktar = Link("Muktar Mohamed", MuktarUrl);
var abas = Link("Abas Nur", AbasUrl);

string Page(string title, string active, string body) => $$"""
<!doctype html>
<html lang="en">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<title>{{title}} / CloudSec</title>
<style>
  :root { --bg:#000; --text:#e7e9ea; --muted:#71767b; --line:#2f3336; --blue:#1d9bf0; --hover:rgba(231,233,234,.1); --panel:#16181c; }
  * { box-sizing:border-box; }
  body { margin:0; background:var(--bg); color:var(--text); font-family:"Segoe UI",system-ui,Roboto,Helvetica,Arial,sans-serif; font-size:15px; }
  a { color:var(--blue); text-decoration:none; }
  a:hover { text-decoration:underline; }
  .shell { display:grid; grid-template-columns:260px 600px 350px; justify-content:center; min-height:100vh; }
  .left { padding:8px 12px; position:sticky; top:0; height:100vh; }
  .logo { display:inline-block; font-size:26px; font-weight:800; color:#fff; padding:10px 14px; border-radius:999px; }
  .logo:hover { background:var(--hover); text-decoration:none; }
  .logo span { color:var(--blue); }
  .nav a { display:flex; align-items:center; gap:18px; color:var(--text); font-size:20px; padding:12px 16px; border-radius:999px; width:fit-content; }
  .nav a:hover { background:var(--hover); text-decoration:none; }
  .nav a.on { font-weight:800; }
  .postbtn { display:block; background:var(--blue); color:#fff; text-align:center; font-weight:700; font-size:17px; padding:14px; border-radius:999px; margin:16px 8px; }
  .postbtn:hover { background:#1a8cd8; text-decoration:none; }
  .mid { border-left:1px solid var(--line); border-right:1px solid var(--line); min-height:100vh; }
  .bar { position:sticky; top:0; z-index:5; background:rgba(0,0,0,.75); backdrop-filter:blur(10px); border-bottom:1px solid var(--line); }
  .bar h1 { font-size:20px; margin:0; padding:14px 16px; }
  .tabs { display:flex; }
  .tabs div { flex:1; text-align:center; padding:14px 0; color:var(--muted); font-weight:600; position:relative; }
  .tabs div:hover { background:var(--hover); }
  .tabs div.on { color:var(--text); font-weight:800; }
  .tabs div.on::after { content:""; position:absolute; left:50%; transform:translateX(-50%); bottom:0; height:4px; width:56px; background:var(--blue); border-radius:999px; }
  .composer { display:flex; gap:12px; padding:14px 16px; border-bottom:1px solid var(--line); align-items:center; }
  .composer .ph { flex:1; color:var(--muted); font-size:20px; }
  .composer .btn { background:var(--blue); color:#fff; font-weight:700; padding:8px 18px; border-radius:999px; opacity:.6; }
  .avatar { width:44px; height:44px; border-radius:50%; flex:none; display:grid; place-items:center; color:#fff; font-weight:700;
            background:linear-gradient(135deg,#1d9bf0,#7856ff); }
  .avatar.g { background:linear-gradient(135deg,#00ba7c,#1d9bf0); }
  .post { display:flex; gap:12px; padding:14px 16px; border-bottom:1px solid var(--line); }
  .post:hover { background:rgba(255,255,255,.03); }
  .post .body { flex:1; min-width:0; }
  .post .who b { color:var(--text); }
  .post .who span { color:var(--muted); }
  .post p { margin:4px 0 10px; line-height:1.45; }
  .acts { display:flex; justify-content:space-between; max-width:420px; color:var(--muted); font-size:14px; }
  .acts span:hover { color:var(--blue); }
  .cover { height:170px; background:linear-gradient(135deg,#1d9bf0,#7856ff 60%,#00ba7c); }
  .profile { padding:0 16px 16px; border-bottom:1px solid var(--line); }
  .profile .avatar { width:84px; height:84px; font-size:28px; margin-top:-42px; border:4px solid #000; }
  .profile h2 { margin:8px 0 2px; font-size:22px; }
  .muted { color:var(--muted); }
  .section { padding:16px; border-bottom:1px solid var(--line); }
  .section h2 { margin:0 0 10px; font-size:22px; }
  .row { display:flex; align-items:center; gap:12px; padding:10px 0; }
  .row b { display:block; }
  .right { padding:12px 24px; }
  .search { background:var(--panel); border-radius:999px; padding:12px 18px; color:var(--muted); margin-bottom:16px; }
  .widget { background:var(--panel); border-radius:16px; padding:14px 16px; margin-bottom:16px; }
  .widget h3 { margin:0 0 8px; font-size:20px; }
  .follow { margin-left:auto; background:#eff3f4; color:#0f1419 !important; font-weight:700; padding:6px 16px; border-radius:999px; }
  .follow:hover { background:#d7dbdc; text-decoration:none !important; }
  .chip { display:inline-block; background:rgba(29,155,240,.15); color:var(--blue); border-radius:999px; padding:2px 10px; font-weight:700; font-size:13px; }
  .meta { color:var(--muted); font-size:13px; word-break:break-all; margin-top:6px; }
  footer { color:var(--muted); font-size:13px; padding:12px 4px; }
  @media (max-width:1100px) { .shell { grid-template-columns:80px minmax(0,600px); } .right { display:none; }
     .nav a { font-size:0; gap:0; } .nav a i { font-size:22px; font-style:normal; } .postbtn { display:none; } .logo { font-size:20px; padding:8px; } }
  @media (max-width:700px) { .shell { grid-template-columns:minmax(0,1fr); } .left { display:none; } }
</style>
</head>
<body>
<div class="shell">
  <div class="left">
    <a class="logo" href="/">Cloud<span>Sec</span></a>
    <div class="nav">
      <a href="/" class="{{(active == "home" ? "on" : "")}}"><i>&#127968;</i> Home</a>
      <a href="/about" class="{{(active == "about" ? "on" : "")}}"><i>&#9432;</i> About</a>
      <a href="/contact" class="{{(active == "contact" ? "on" : "")}}"><i>&#9993;</i> Contact</a>
      <a href="/health"><i>&#10084;</i> Health</a>
    </div>
    <a class="postbtn" href="/contact">Post</a>
  </div>
  <main class="mid">
{{body}}
  </main>
  <div class="right">
    <div class="search">Search CloudSec</div>
    <div class="widget">
      <h3>Contributors</h3>
      <div class="row"><div class="avatar">MM</div><div><b>{{muktar}}</b><span class="muted">Contributor</span></div><a class="follow" href="{{MuktarUrl}}" target="_blank" rel="noopener">View</a></div>
      <div class="row"><div class="avatar g">AN</div><div><b>{{abas}}</b><span class="muted">Contributor</span></div><a class="follow" href="{{AbasUrl}}" target="_blank" rel="noopener">View</a></div>
    </div>
    <div class="widget">
      <h3>Deployment</h3>
      <span class="chip">{{slot}} SLOT</span>
      <div class="meta">Host: {{host}}</div>
      <div class="meta">Version: {{version}}</div>
    </div>
    <footer>&copy; 2026 CloudSec &middot; Contributors: {{muktar}} &amp; {{abas}}</footer>
  </div>
</div>
</body>
</html>
""";

string Post(string initials, string cls, string author, string when, string text, string stats) => $"""
<div class="post">
  <div class="avatar {cls}">{initials}</div>
  <div class="body">
    <div class="who"><b>{author}</b> <span>&middot; {when}</span></div>
    <p>{text}</p>
    <div class="acts">{stats}</div>
  </div>
</div>
""";

const string Stats = "<span>&#128172; 6</span><span>&#128257; 3</span><span>&#9825; 24</span><span>&#128202; 1.2K</span>";

app.MapGet("/", () => Results.Content(Page("Home", "home", $"""
<div class="bar"><h1>Home</h1>
  <div class="tabs"><div class="on">For you</div><div>Following</div></div></div>
<div class="composer"><div class="avatar">CS</div><div class="ph">What is happening?</div><div class="btn">Post</div></div>
{Post("MM", "", muktar, "now", "Pushed to the <b>dev</b> branch and the pipeline built and deployed the app to the dev slot. &#128640;", Stats)}
{Post("AN", "g", abas, "1h", "Slots let dev, qa and production run the same app. A swap promotes a tested build to production.", Stats)}
{Post("CS", "", "CloudSec", "1d", "Secure cloud delivery on Azure, built and released by a GitHub Actions pipeline.", Stats)}
{Post("CS", "", "CloudSec", "2d", "Hosted on Azure App Service, with sign-in to Azure handled by a managed identity.", Stats)}
"""), "text/html"));

app.MapGet("/about", () => Results.Content(Page("About", "about", $"""
<div class="bar"><h1>About</h1></div>
<div class="cover"></div>
<div class="profile"><div class="avatar">CS</div>
  <h2>CloudSec</h2><div class="muted">Secure cloud delivery on Azure</div></div>
<div class="section">
  <p>CloudSec is a demo project showing a GitHub Actions pipeline that deploys one app to three Azure App Service slots.</p>
  <h2>Contributions</h2>
  <div class="row"><div class="avatar">MM</div><b>{muktar}</b></div>
  <div class="row"><div class="avatar g">AN</div><b>{abas}</b></div>
</div>
"""), "text/html"));

app.MapGet("/contact", () => Results.Content(Page("Contact", "contact", $"""
<div class="bar"><h1>Contact</h1></div>
<div class="section">
  <p>Reach the CloudSec team on LinkedIn:</p>
  <div class="row"><div class="avatar">MM</div><b>{muktar}</b></div>
  <div class="row"><div class="avatar g">AN</div><b>{abas}</b></div>
</div>
"""), "text/html"));

app.MapGet("/health", () => Results.Ok(new { status = "healthy", slot, host, version }));

app.Run();