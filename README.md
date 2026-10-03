# Bisheb Fullstack Backend - .NET Monorepo

A modern .NET 8 backend monorepo with ASP.NET Core, EF Core, PostgreSQL, SignalR, Hangfire, MassTransit, and .NET Aspire orchestration.

## 📁 Project Structure

```
bisheb-fullstack-BE/
├── src/
│   ├── Bisheb.Aspire.AppHost/              # Aspire orchestration host
│   ├── Bisheb.Aspire.ServiceDefaults/      # Shared OpenTelemetry & health checks
│   ├── Bisheb.Api/                         # ASP.NET Core API & SignalR
│   ├── Bisheb.Core/                        # Domain entities & business logic
│   ├── Bisheb.Infrastructure/              # MediatR handlers & business services
│   └── Bisheb.Persistence/                 # EF Core DbContext & migrations
├── tests/
│   └── Bisheb.Tests.Unit/                  # xUnit test suite
├── bisheb.sln                              # Solution file
└── README.md
```

## 🚀 Quick Start

### Prerequisites
- .NET 8 SDK
- PostgreSQL 14+
- Docker (optional, for Aspire)

### Setup

```bash
# Restore NuGet packages
dotnet restore

# Run migrations
dotnet ef database update -p src/Bisheb.Persistence

# Run with Aspire (recommended)
dotnet run --project src/Bisheb.Aspire.AppHost

# Or run API directly
dotnet run --project src/Bisheb.Api
```

API will be available at `http://localhost:5000`
Swagger UI at `http://localhost:5000/swagger`
Hangfire Dashboard at `http://localhost:5000/hangfire`

## 📦 Project Breakdown

### `Bisheb.Aspire.AppHost`
.NET Aspire orchestration host for local development.

**Features:**
- Automatically manages PostgreSQL, RabbitMQ, and API services
- Built-in Grafana & Prometheus dashboards
- OpenTelemetry instrumentation for tracing & metrics
- One-command startup for entire stack

**Run:**
```bash
dotnet run --project src/Bisheb.Aspire.AppHost
```

### `Bisheb.Api`
ASP.NET Core REST API with SignalR real-time capabilities.

**Features:**
- Minimal APIs & Controllers
- SignalR for real-time notifications
- Hangfire for background jobs & reminders
- MassTransit event bus (RabbitMQ)
- CORS pre-configured for frontend
- Serilog structured logging
- Swagger/OpenAPI documentation

**Controllers:**
- `GET /api/health` - Health check
- `SignalR Hub` - `/hubs/notifications`

**Run:**
```bash
dotnet run --project src/Bisheb.Api
```

### `Bisheb.Core`
Domain layer with entities and business logic.

**Contains:**
- `User` entity with basic auth properties
- Extensible for domain events

### `Bisheb.Infrastructure`
Application services and MediatR handlers.

**Features:**
- MediatR CQRS pattern ready
- Dependency injection extensions
- Business logic & use cases

### `Bisheb.Persistence`
Data access layer with EF Core.

**Features:**
- `BishebDbContext` configured for PostgreSQL
- Fluent API entity mappings
- Migration support
- Connection pooling

**Connection String:**
```
Server=localhost;Port=5432;Database=bisheb;User Id=postgres;Password=postgres;
```

### `Bisheb.Tests.Unit`
xUnit test suite with Moq.

**Run tests:**
```bash
dotnet test
```

## 🔌 Integrations

### SignalR (Real-time)
```csharp
app.MapHub<NotificationHub>("/hubs/notifications");

// Send to all
await Clients.All.SendAsync("ReceiveNotification", message);

// Send to user
await Clients.User(userId).SendAsync("ReceiveNotification", message);
```

### Hangfire (Background Jobs)
Hangfire Dashboard: `http://localhost:5000/hangfire`

```csharp
BackgroundJob.Enqueue(() => SendReminderEmail(userId));
RecurringJob.AddOrUpdate("daily-cleanup", 
    () => CleanupOldData(), 
    Cron.Daily);
```

### MassTransit + RabbitMQ (Events & Commands)
```csharp
// Publish event
await _bus.Publish(new UserCreatedEvent { UserId = userId });

// Consume event
public class UserCreatedEventConsumer : IConsumer<UserCreatedEvent>
{
    public async Task Consume(ConsumeContext<UserCreatedEvent> context)
    {
        // Handle event
    }
}
```

### OpenTelemetry (Observability)
Automatically configured via `Bisheb.Aspire.ServiceDefaults`:
- **Tracing:** ASP.NET Core & HTTP calls
- **Metrics:** Performance counters
- **Logs:** Structured logging with Serilog

Visualized in Grafana via Aspire.

## 📊 Database

### Connection
PostgreSQL via EF Core with NpgSQL provider.

### Migrations
```bash
# Create migration
dotnet ef migrations add MigrationName -p src/Bisheb.Persistence

# Apply migration
dotnet ef database update -p src/Bisheb.Persistence

# Revert last migration
dotnet ef database update PreviousMigrationName -p src/Bisheb.Persistence
```

### Initial Schema
- **Users** table with email uniqueness constraint
- Automatic `CreatedAt` / `UpdatedAt` timestamps

## 🧪 Testing

```bash
# Run all tests
dotnet test

# Run with coverage
dotnet test /p:CollectCoverage=true /p:CoverageFormat=opencover

# Run specific test class
dotnet test --filter "FullyQualifiedName~UserTests"
```

## 📝 Development Workflow

### Adding a New Feature

1. **Define entity** in `Bisheb.Core/Entities/`
2. **Create migration** in `Bisheb.Persistence/`
3. **Add repository/handler** in `Bisheb.Infrastructure/`
4. **Create API endpoint** in `Bisheb.Api/Controllers/`
5. **Write tests** in `Bisheb.Tests.Unit/`

### Adding MassTransit Event

1. Define event class
2. Create consumer (`IConsumer<TEvent>`)
3. Register in `Program.cs`

```csharp
x.AddConsumer<YourEventConsumer>();
```

## 🔐 Security

- CORS configured for localhost:5173 (frontend)
- Password hashing ready in User entity
- JWT authentication can be added via `AddAuthentication`

## 📚 Useful Commands

```bash
# Build entire solution
dotnet build

# Clean
dotnet clean

# Format code
dotnet format

# Check for vulnerabilities
dotnet list package --vulnerable

# Publish for deployment
dotnet publish -c Release --no-self-contained
```

## 🌐 API Examples

### Health Check
```bash
curl http://localhost:5000/api/health
```

### SignalR Client (JavaScript)
```javascript
const connection = new signalR.HubConnectionBuilder()
    .withUrl("http://localhost:5000/hubs/notifications")
    .withAutomaticReconnect()
    .build();

connection.on("ReceiveNotification", (sender, message) => {
    console.log(`${sender}: ${message}`);
});

await connection.start();
```

## 📖 Resources

- [ASP.NET Core Documentation](https://docs.microsoft.com/aspnet/core)
- [Entity Framework Core](https://docs.microsoft.com/ef/core)
- [SignalR Documentation](https://docs.microsoft.com/aspnet/core/signalr/introduction)
- [Hangfire Documentation](https://docs.hangfire.io)
- [MassTransit Documentation](https://masstransit.io)
- [.NET Aspire](https://learn.microsoft.com/en-us/dotnet/aspire)

## 🚢 Deployment

### Docker
```bash
docker build -t bisheb-api .
docker run -e ConnectionStrings__bishep-db="..." -p 5000:5000 bisheb-api
```

### Azure App Service
```bash
az webapp up --name bisheb-api --resource-group bisheb-rg
```

## 🛠️ Troubleshooting

**Database connection fails:**
```bash
# Verify connection string in appsettings.json
# Ensure PostgreSQL is running and accessible
```

**SignalR not connecting:**
- Check CORS policy includes frontend URL
- Verify `/hubs/notifications` endpoint is mapped

**Hangfire jobs not running:**
- Check PostgreSQL is accessible
- Verify Hangfire server is started in Program.cs

## 📞 Contributing

Follow CLEAN Architecture principles:
- **Core** = Domain
- **Infrastructure** = Application Services
- **Persistence** = Data Access
- **Api** = Presentation
