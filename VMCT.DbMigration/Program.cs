
using FluentMigrator.Runner;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

var config = new ConfigurationBuilder().AddEnvironmentVariables().Build();
var connectionString = config.GetConnectionString("Default") ?? config["VMCT_DB_CONNECTION"];
if (string.IsNullOrWhiteSpace(connectionString))
{
    Console.Error.WriteLine("Set VMCT_DB_CONNECTION or ConnectionStrings__Default before running migrations.");
    return 1;
}

try
{
    var csb = new NpgsqlConnectionStringBuilder(connectionString);
    Console.WriteLine($"Target: {csb.Host}:{csb.Port}/{csb.Database}");

    using var services = new ServiceCollection()
        .AddFluentMigratorCore()
        .ConfigureRunner(rb => rb
            .AddPostgres()
            .WithGlobalConnectionString(connectionString)
            .ScanIn(typeof(Program).Assembly).For.Migrations())
        .AddLogging(lb => lb.AddFluentMigratorConsole())
        .BuildServiceProvider(false);

    using var scope = services.CreateScope();
    var runner = scope.ServiceProvider.GetRequiredService<IMigrationRunner>();
    runner.MigrateUp();

    Console.WriteLine("Migrations completed.");
    return 0;
}
catch (Exception exception)
{
    Console.Error.WriteLine($"Migration failed: {exception.Message}");
    return 1;
}
