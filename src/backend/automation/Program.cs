using CyberPortal.Automation.Data;
using CyberPortal.Automation.Services;
using CyberPortal.Automation.Services.Interfaces;
using CyberPortal.Automation.Services.Models;
using Microsoft.EntityFrameworkCore;
using Serilog;
using Serilog.Formatting.Compact;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .WriteTo.Console(new RenderedCompactJsonFormatter())
    .CreateLogger();
builder.Host.UseSerilog();

builder.Services.AddDbContext<AutomationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddHttpClient("NvdClient");
builder.Services.AddHttpClient("RssClient");
builder.Services.AddHttpClient("VertexAiClient");
builder.Services.Configure<VertexAiOptions>(builder.Configuration.GetSection(VertexAiOptions.SectionName));

builder.Services.AddScoped<IIocExtractor, IocExtractor>();
builder.Services.AddScoped<INvdClient, NvdClient>();
builder.Services.AddScoped<IRssFeedClient, RssFeedClient>();
builder.Services.AddScoped<IAiBudgetService, AiBudgetService>();
builder.Services.AddScoped<IVertexAiClient, VertexAiClient>();
builder.Services.AddScoped<IArticleEnrichmentService, ArticleEnrichmentService>();
builder.Services.AddScoped<IIngestionService, IngestionService>();

var app = builder.Build();

var port = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrWhiteSpace(port))
{
    app.Urls.Add($"http://0.0.0.0:{port}");
}

app.MapPost("/scheduler/ingest", async (IIngestionService ingestionService, CancellationToken cancellationToken) =>
{
    var summary = await ingestionService.RunAsync(cancellationToken);
    return Results.Ok(summary);
});

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.Run();
