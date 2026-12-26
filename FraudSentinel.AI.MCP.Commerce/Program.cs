using FraudSentinel.AI.Core.Services;
using FraudSentinel.AI.MCP.Commerce.Data;
using FraudSentinel.AI.MCP.Commerce.Middleware;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContextFactory<FraudDbContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("FraudDb") ?? "Data Source=fraudsentinel-commerce.db";
    connectionString = NormalizeSqliteConnectionString(connectionString, builder.Environment.ContentRootPath);
    options.UseSqlite(connectionString);
});

builder.Services.AddSingleton<IFraudDetectionService, FraudDetectionService>();

builder.Services
    .AddMcpServer()
    .WithHttpTransport()
    .WithToolsFromAssembly();

var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    var factory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<FraudDbContext>>();
    await using var db = await factory.CreateDbContextAsync();
    await db.Database.EnsureCreatedAsync();
}

app.UseHttpsRedirection();

app.UseWhen(
    context => context.Request.Path.StartsWithSegments("/mcp"),
    branch => { branch.UseMiddleware<ApiKeyMiddleware>(); });

app.MapGet("/health", () => Results.Ok(new { service = "FraudSentinel.AI.MCP.Commerce", domain = "commerce", status = "Healthy", utc = DateTime.UtcNow }));
app.MapMcp("/mcp");

await app.RunAsync();

static string NormalizeSqliteConnectionString(string connectionString, string contentRoot)
{
    const string prefix = "Data Source=";
    if (!connectionString.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
    {
        return connectionString;
    }

    var dbPath = connectionString[prefix.Length..].Trim();
    if (string.IsNullOrWhiteSpace(dbPath))
    {
        return connectionString;
    }

    if (!Path.IsPathRooted(dbPath))
    {
        dbPath = Path.Combine(contentRoot, dbPath);
    }

    var directory = Path.GetDirectoryName(dbPath);
    if (!string.IsNullOrWhiteSpace(directory))
    {
        Directory.CreateDirectory(directory);
    }

    return prefix + dbPath;
}
