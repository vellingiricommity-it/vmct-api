using FluentMigrator;

namespace DBMigration.Migrations;

[Migration(2)]
public sealed class MigrationVMCT002 : BaseMigration
{
    protected override string[] SqlFileNames =>
    [
        "ChangeUsersIdToUuid.sql"
    ];
}
