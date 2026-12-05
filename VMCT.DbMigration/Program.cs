using FluentMigrator.Runner;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

var environment = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT") ?? "Development";

var configBuilder = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false)
    .AddJsonFile($"appsettings.{environment}.json", optional: true);

if (environment == "Development")
    configBuilder.AddUserSecrets<Program>(optional: true);

var config = configBuilder.AddEnvironmentVariables().Build();

var connectionString = config.GetConnectionString("Default");
if (string.IsNullOrWhiteSpace(connectionString))
{
    Console.Error.WriteLine("ConnectionStrings:Default is not configured.");
    return 1;
}

try
{
    Console.WriteLine($"Environment: {environment}");
    var csb = new NpgsqlConnectionStringBuilder(connectionString);
    Console.WriteLine($"Target: {csb.Host}:{csb.Port}/{csb.Database}");

    if (bool.TryParse(config["Migration:CreateDatabaseIfMissing"], out var create) && create)
        EnsureDatabaseExists(connectionString);

    var services = new ServiceCollection()
        .AddFluentMigratorCore()
        .ConfigureRunner(rb => rb
            .AddPostgres()
            .WithGlobalConnectionString(connectionString)
            .ScanIn(typeof(Program).Assembly).For.Migrations())
        .AddLogging(lb => lb.AddFluentMigratorConsole())
        .BuildServiceProvider(false);

    using var scope = services.CreateScope();
    var runner = scope.ServiceProvider.GetRequiredService<IMigrationRunner>();

    if (args.Contains("--down"))
    {
        if (environment == "Production")
        {
            Console.Error.WriteLine("Rollback is blocked in Production.");
            return 1;
        }
        runner.MigrateDown(0);
    }
    else
    {
        runner.MigrateUp();
    }

    Console.WriteLine("Migrations completed.");
    return 0;
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Migration failed: {ex.Message}");
    return 1;
}

static void EnsureDatabaseExists(string connectionString)
{
    var csb = new NpgsqlConnectionStringBuilder(connectionString);
    var dbName = csb.Database!;
    csb.Database = "postgres"; // connect to the default maintenance DB

    using var conn = new NpgsqlConnection(csb.ConnectionString);
    conn.Open();

    using var check = new NpgsqlCommand("SELECT 1 FROM pg_database WHERE datname = @name", conn);
    check.Parameters.AddWithValue("name", dbName);
    if (check.ExecuteScalar() is not null) return;

    using var create = new NpgsqlCommand($"CREATE DATABASE \"{dbName.Replace("\"", "\"\"")}\"", conn);
    create.ExecuteNonQuery();
    Console.WriteLine($"Database '{dbName}' created.");
}