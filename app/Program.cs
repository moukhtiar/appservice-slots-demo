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

const string MuktarUrl = "https://www.linkedin.com/in/muktar-mo/";
const string AbasUrl = "https://www.linkedin.com/in/abasnur/";
var muktar = $"<a href=\"{MuktarUrl}\" target=\"_blank\" rel=\"noopener\">Muktar Mohamed</a>";
var abas = $"<a href=\"{AbasUrl}\" target=\"_blank\" rel=\"noopener\">Abas Nur</a>";

string Page(string title, string body) => $$"""
<!doctype html>
<html lang="en">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<title>{{title}} - CloudSec</title>
<style>
  :root { --bg:#070d17; --panel:#0f1b2d; --line:#1d2f4a; --text:#e6edf6; --muted:#9db0c7;
          --blue:#3b9eff; --cyan:#22d3ee; --violet:#8b5cf6; }
  * { box-sizing:border-box; }
  body { margin:0; background:var(--bg); color:var(--text);
         font-family:"Segoe UI",system-ui,-apple-system,Roboto,Arial,sans-serif; line-height:1.6; }
  a { color:var(--cyan); text-decoration:none; }
  a:hover { text-decoration:underline; }
  nav { position:sticky; top:0; z-index:10; background:rgba(7,13,23,.85); backdrop-filter:blur(8px);
        border-bottom:1px solid var(--line); display:flex; align-items:center; gap:28px; padding:0 28px; height:62px; }
  .brand { font-size:22px; font-weight:700; color:#fff; letter-spacing:.4px; }
  .brand span { background:linear-gradient(90deg,var(--blue),var(--cyan)); -webkit-background-clip:text;
                background-clip:text; color:transparent; }
  .brand:hover { text-decoration:none; }
  nav .links a { color:var(--muted); margin-right:22px; font-size:15px; padding:6px 0;
                 border-bottom:2px solid transparent; transition:.2s; }
  nav .links a:hover { color:#fff; border-color:var(--blue); text-decoration:none; }
  .wrap { max-width:1060px; margin:0 auto; padding:0 24px; }
  .hero { margin:36px 0 34px; padding:64px 48px; border-radius:18px; border:1px solid var(--line);
          background:radial-gradient(900px 300px at 85% -10%,rgba(59,158,255,.35),transparent 60%),
                     radial-gradient(700px 300px at 0% 110%,rgba(139,92,246,.30),transparent 60%),var(--panel);
          animation:rise .7s ease both; }
  .hero .tag { display:inline-block; font-size:13px; letter-spacing:1.5px; text-transform:uppercase;
               color:var(--cyan); border:1px solid rgba(34,211,238,.4); border-radius:999px; padding:4px 14px; margin-bottom:18px; }
  .hero h1 { font-size:clamp(34px,5.4vw,60px); line-height:1.08; margin:0 0 14px; font-weight:700; }
  .hero h1 em { font-style:normal; background:linear-gradient(90deg,var(--blue),var(--cyan));
                -webkit-background-clip:text; background-clip:text; color:transparent; }
  .hero p { font-size:19px; color:var(--muted); max-width:640px; margin:0 0 26px; }
  .btn { display:inline-block; background:linear-gradient(90deg,var(--blue),var(--violet)); color:#fff;
         padding:12px 24px; border-radius:10px; font-weight:600; transition:transform .2s, box-shadow .2s; }
  .btn:hover { transform:translateY(-2px); box-shadow:0 8px 24px rgba(59,158,255,.35); text-decoration:none; }
  h2 { font-size:26px; margin:40px 0 16px; font-weight:600; }
  .grid { display:grid; grid-template-columns:repeat(auto-fit,minmax(240px,1fr)); gap:20px; }
  .card { background:var(--panel); border:1px solid var(--line); border-radius:14px; padding:24px;
          transition:transform .25s, border-color .25s, box-shadow .25s; animation:rise .7s ease both; }
  .card:hover { transform:translateY(-5px); border-color:var(--blue); box-shadow:0 12px 30px rgba(0,0,0,.4); }
  .card .icon { font-size:28px; margin-bottom:10px; }
  .card h3 { margin:0 0 8px; font-size:20px; }
  .card p { margin:0; color:var(--muted); }
  .person { display:flex; align-items:center; gap:16px; }
  .avatar { width:54px; height:54px; border-radius:50%; flex:none; display:grid; place-items:center;
            font-weight:700; font-size:19px; color:#fff; background:linear-gradient(135deg,var(--blue),var(--violet)); }
  .person b { display:block; font-size:18px; }
  .person small { color:var(--muted); }
  footer { margin-top:60px; padding:26px 0 40px; border-top:1px solid var(--line); color:var(--muted); font-size:14px; }
  footer .meta { margin-top:6px; font-size:13px; opacity:.8; word-break:break-all; }
  @keyframes rise { from { opacity:0; transform:translateY(14px); } to { opacity:1; transform:none; } }
</style>
</head>
<body>
<nav>
  <a class="brand" href="/">Cloud<span>Sec</span></a>
  <div class="links"><a href="/">Home</a><a href="/about">About</a><a href="/contact">Contact</a></div>
</nav>
<div class="wrap">
{{body}}
<footer>
  &copy; 2026 CloudSec &nbsp;&middot;&nbsp; Contributors: {{muktar}} &amp; {{abas}}
  <div class="meta">Host: {{host}} &nbsp;&middot;&nbsp; Version: {{version}}</div>
</footer>
</div>
</body>
</html>
""";

string People() => $"""
<div class="grid">
  <div class="card person"><div class="avatar">MM</div>
    <div><b>{muktar}</b><small>Contributor &middot; LinkedIn</small></div></div>
  <div class="card person"><div class="avatar">AN</div>
    <div><b>{abas}</b><small>Contributor &middot; LinkedIn</small></div></div>
</div>
""";

app.MapGet("/", () => Results.Content(Page("Home", $"""
<section class="hero">
  <span class="tag">Secure by design</span>
  <h1>Welcome to <em>CloudSec</em></h1>
  <p>Secure cloud delivery on Azure, built and released by a GitHub Actions pipeline.</p>
  <a class="btn" href="/about">Learn more &rarr;</a>
</section>
<div class="grid">
  <div class="card"><div class="icon">&#9881;</div><h3>Pipeline</h3>
    <p>Every push to a branch builds the app and deploys it to its own slot.</p></div>
  <div class="card"><div class="icon">&#128256;</div><h3>Slots</h3>
    <p>dev, qa and production run the same app, and a swap promotes a tested build.</p></div>
  <div class="card"><div class="icon">&#128274;</div><h3>Azure</h3>
    <p>Hosted on App Service, with sign-in to Azure handled by a managed identity.</p></div>
</div>
<h2>Contributors</h2>
{People()}
"""), "text/html"));

app.MapGet("/about", () => Results.Content(Page("About", $"""
<h2>About CloudSec</h2>
<p style="color:var(--muted);max-width:720px">CloudSec is a demo project showing a GitHub Actions pipeline that deploys one app to three Azure App Service slots.</p>
<h2>Contributions</h2>
{People()}
"""), "text/html"));

app.MapGet("/contact", () => Results.Content(Page("Contact", $"""
<h2>Contact</h2>
<p style="color:var(--muted)">Reach the CloudSec team on LinkedIn:</p>
{People()}
"""), "text/html"));

app.MapGet("/health", () => Results.Ok(new { status = "healthy", host, version }));

app.Run();