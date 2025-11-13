using PostsApi.Repositories;
using DotNetEnv;
using Microsoft.Extensions.FileProviders;
using Microsoft.AspNetCore.HttpOverrides;

// Load .env file
Env.Load();

var builder = WebApplication.CreateBuilder(args);

// Get DATABASE_URL from environment
var databaseUrl = Environment.GetEnvironmentVariable("DATABASE_URL");
if (string.IsNullOrEmpty(databaseUrl))
{
    Console.WriteLine("Warning: DATABASE_URL not set. Please configure it in .env or environment variables.");
    databaseUrl = "Host=localhost;Database=postdb;Username=postgres;Password=postgres";
}

// Add services
builder.Services.AddControllers();
builder.Services.AddSingleton(new MovieRepository(databaseUrl));
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

app.UseCors();

// Honor reverse proxy headers for correct Request.Scheme/Host (useful on Render/behind proxies)
app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedProto | ForwardedHeaders.XForwardedHost
});

// Serve static files from wwwroot
var uploadsPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
Directory.CreateDirectory(uploadsPath);

// Serve default static files from wwwroot
app.UseStaticFiles();

// Serve files from wwwroot/uploads at /uploads
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(uploadsPath),
    RequestPath = "/uploads"
});

app.MapControllers();

app.MapGet("/", () => new { message = "PE Exam .NET Backend is running" });

var port = Environment.GetEnvironmentVariable("PORT") ?? "5000";
app.Run($"http://0.0.0.0:{port}");
