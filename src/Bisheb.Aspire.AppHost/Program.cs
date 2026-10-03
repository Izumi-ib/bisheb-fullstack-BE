var builder = DistributedApplication.CreateBuilder(args);

// PostgreSQL
var postgres = builder.AddPostgres("postgres")
    .WithPgAdmin();

var postgresDb = postgres.AddDatabase("bisheb-db");

// RabbitMQ
var rabbitmq = builder.AddRabbitMQ("rabbitmq")
    .WithManagementPlugin();

// API Service
builder.AddProject<Projects.Bisheb_Api>("api")
    .WithReference(postgresDb)
    .WithReference(rabbitmq)
    .WithHttpEndpoint(port: 5000, name: "http");

// Build and run
await builder.Build().RunAsync();
