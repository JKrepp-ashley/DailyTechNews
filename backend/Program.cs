using DailyNews.Api.Commands;
using DailyNews.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Configure CORS for React frontend
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy.WithOrigins(
                "http://localhost:5173",
                "http://localhost:5174",
                "http://localhost:3000")
              .SetIsOriginAllowedToAllowWildcardSubdomains()
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();

        // Also allow GitHub Codespaces URLs
        policy.SetIsOriginAllowed(origin =>
        {
            if (string.IsNullOrWhiteSpace(origin)) return false;

            // Allow localhost
            if (origin.StartsWith("http://localhost:")) return true;

            // Allow GitHub Codespaces preview URLs
            if (origin.Contains(".preview.app.github.dev")) return true;
            if (origin.Contains(".githubpreview.dev")) return true;

            return false;
        });
    });
});

// Register HttpClient for HackerNews API (this also registers the service)
// Configure to NOT use default credentials
builder.Services.AddHttpClient<HackerNewsService>()
    .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
    {
        UseDefaultCredentials = false,
        PreAuthenticate = false
    });

// Register commands (needed by factory)
builder.Services.AddTransient<HackerNewsCommand>();

// Register Command Factory
builder.Services.AddSingleton<NewsCommandFactory>();

// Configure logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseDeveloperExceptionPage();
}

// Use CORS before other middleware
app.UseCors("AllowReactApp");

// Don't redirect to HTTPS in development to make it easier to run locally
// app.UseHttpsRedirection();

app.MapControllers();

// Add a simple health check endpoint
app.MapGet("/health", () => new { status = "OK", message = "Backend is running!" });

app.Run();
