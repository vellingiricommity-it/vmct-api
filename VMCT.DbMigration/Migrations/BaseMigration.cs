using FluentMigrator;
namespace DBMigration.Migrations;

public abstract class BaseMigration : Migration
{
    protected abstract string[] SqlFileNames { get; }
    public override void Up()
    {
        var sqlDirectory = Path.Combine(AppContext.BaseDirectory, "SqlScripts");
        foreach (var sqlFileName in SqlFileNames)
        {
            var sqlFiles = Directory.GetFiles(sqlDirectory, sqlFileName, SearchOption.AllDirectories);
            if (sqlFiles.Length == 0)
                throw new FileNotFoundException($"SQL file not found: {sqlFileName}");
            if (sqlFiles.Length > 1)
                throw new InvalidOperationException($"Multiple SQL files found: {sqlFileName}");
            var sql = File.ReadAllText(sqlFiles[0]);
            if (string.IsNullOrWhiteSpace(sql))
                throw new InvalidOperationException($"SQL file is empty: {sqlFileName}");
            Execute.Sql(sql);
            Console.WriteLine($"Executed SQL file: {sqlFileName}");
        }
    }
    public override void Down()
    {
        throw new NotSupportedException("Database rollback is not supported.");
    }
}