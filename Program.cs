using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using RomanPortfolio.Data;
using RomanPortfolio.Services;

var builder = WebApplication.CreateBuilder(args);

// MVC
builder.Services.AddControllersWithViews();

// EF Core + SQLite — store the database in App_Data using an absolute path so it
// works on any host (shared hosting, containers) regardless of the working directory.
var dataDir = Path.Combine(builder.Environment.ContentRootPath, "App_Data");
Directory.CreateDirectory(dataDir);
var dbPath = Path.Combine(dataDir, "portfolio.db");
builder.Services.AddDbContext<PortfolioContext>(options =>
    options.UseSqlite($"Data Source={dbPath}"));

// Respect X-Forwarded-* headers from Cloudflare / the host's reverse proxy so
// HTTPS redirects and generated URLs use the correct scheme (avoids redirect loops).
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownNetworks.Clear();
    options.KnownProxies.Clear();
});

// Application services
builder.Services.AddScoped<IPortfolioService, PortfolioService>();
builder.Services.AddScoped<IEmailService, EmailService>();

// Session (used for the protected message inbox)
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// Create the database (if needed) and seed it with CV data on startup.
// If the existing database's schema is out of date (e.g. a new column was added
// to a model), rebuild it automatically. Data is preserved when the schema matches.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<PortfolioContext>();
    db.Database.EnsureCreated();

    try
    {
        // Probe every table so any schema drift throws here rather than at runtime.
        _ = db.Profiles.AsNoTracking().FirstOrDefault();
        _ = db.Hobbies.AsNoTracking().FirstOrDefault();
        _ = db.ContactMessages.AsNoTracking().FirstOrDefault();
        _ = db.Projects.AsNoTracking().FirstOrDefault();
    }
    catch (Microsoft.Data.Sqlite.SqliteException)
    {
        // Schema is outdated — drop and recreate with the current model.
        db.Database.EnsureDeleted();
        db.Database.EnsureCreated();
    }

    SeedData.Initialize(db);
}

app.UseForwardedHeaders();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

// Serve the user's personal photo folder (configured in appsettings) at /photos,
// so images don't need to be copied into wwwroot.
var extPath = builder.Configuration["ExternalImages:Path"];
var extRequestPath = builder.Configuration["ExternalImages:RequestPath"] ?? "/photos";
if (!string.IsNullOrWhiteSpace(extPath) && Directory.Exists(extPath))
{
    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = new PhysicalFileProvider(extPath),
        RequestPath = extRequestPath
    });
}

app.UseRouting();

app.UseSession();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
