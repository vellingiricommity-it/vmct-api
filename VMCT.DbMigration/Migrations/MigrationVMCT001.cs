using FluentMigrator;
namespace DBMigration.Migrations;
[Migration(1)]
public sealed class MigrationVMCT001 : BaseMigration
{
    protected override string[] SqlFileNames =>
    [
        "CreateUsersTable.sql"
    ];
}