using Bisheb.Aspire.ServiceDefaults;
using Bisheb.Infrastructure;
using Bisheb.Persistence;
using Hangfire;
using Hangfire.PostgreSql;
using MassTransit;
using Serilog;

var builder = WebApplicationBuilder.CreateBuilder(args);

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
builder.Services.AddControllers();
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
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowFrontend");
app.MapControllers();
app.MapHangfireDashboard("/hangfire");
app.MapHub<NotificationHub>("/hubs/notifications");

await app.RunAsync();
