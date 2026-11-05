using Bisheb.Api.Hubs;
using Bisheb.Aspire.ServiceDefaults;
using Bisheb.Core.Entities;
using Bisheb.Infrastructure;
using Bisheb.Infrastructure.Metrics;
using Bisheb.Persistence;
using Hangfire;
using Hangfire.PostgreSql;
using MassTransit;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Serilog;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Serilog
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Debug()
    .WriteTo.Console()
    .WriteTo.File("logs/api-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

// Service Defaults & OpenTelemetry
builder.Host.AddServiceDefaults();

// Add services
builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddSignalR();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173", "http://localhost:3000")
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
});

// Auth: cookie session. Simple on purpose for v1 — no JWT/refresh-token
// machinery (CLAUDE.md: "deliberately simple v1").
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "bisheb_session";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.ExpireTimeSpan = TimeSpan.FromDays(14);
        options.SlidingExpiration = true;
        options.Events.OnRedirectToLogin = context =>
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        };
    });
builder.Services.AddAuthorization();

// Database
var connectionString = builder.Configuration.GetConnectionString("bishep-db")
    ?? throw new InvalidOperationException("Connection string 'bishep-db' not found.");
builder.Services.AddPersistence(connectionString);

// Hangfire
builder.Services.AddHangfire(config =>
{
    config.UsePostgreSqlStorage(connectionString);
});
builder.Services.AddHangfireServer();

// MassTransit with RabbitMQ
builder.Services.AddMassTransit(x =>
{
    x.UsingRabbitMq((context, cfg) =>
    {
        var rabbitMqHost = builder.Configuration.GetConnectionString("rabbitmq")
            ?? throw new InvalidOperationException("Connection string 'rabbitmq' not found.");

        cfg.Host(rabbitMqHost);
        cfg.ConfigureEndpoints(context);
    });
});

// Infrastructure
builder.Services.AddInfrastructure();

var app = builder.Build();

// Migrations
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<BishebDbContext>();
    await db.Database.MigrateAsync();

    if (app.Environment.IsDevelopment())
    {
        await SeedDevAccountAsync(db);
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowFrontend");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapHangfireDashboard("/hangfire");
app.MapHub<NotificationHub>("/hubs/notifications");

RecurringJob.AddOrUpdate<MetricsRetentionJob>(
    "metrics-retention",
    job => job.PurgeOldEventsAsync(CancellationToken.None),
    Cron.Daily);

await app.RunAsync();

// Dev-only convenience so you don't have to sign up on every fresh database.
// Never runs outside Development — real environments get real accounts.
static async Task SeedDevAccountAsync(BishebDbContext db)
{
    const string email = "admin@bisheb.local";
    var exists = await db.Users.AnyAsync(u => u.Email == email);
    if (exists)
    {
        return;
    }

    db.Users.Add(new User
    {
        Email = email,
        FullName = "Admin",
        PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin12345"),
        IsAdmin = true,
    });
    await db.SaveChangesAsync();
}
