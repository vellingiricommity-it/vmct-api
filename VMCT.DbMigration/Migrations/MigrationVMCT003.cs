using FluentMigrator;

namespace DBMigration.Migrations;

[Migration(3)]
public sealed class MigrationVMCT003 : BaseMigration
{
    protected override string[] SqlFileNames =>
    [
        // Adds authentication state and a unique normalized email to existing users.
        "AddIdentityColumnsToUsers.sql",
        // Renames and converts the existing users creation timestamp to the shared UTC format.
        "StandardizeUsersCreatedAtUtc.sql",
        // Creates the UUID-keyed role lookup table.
        "CreateRoleLookupTable.sql",
        // Creates the UUID-keyed permission lookup table.
        "CreatePermissionLookupTable.sql",
        // Creates ID-keyed user-to-role mappings with unique user/role pairs.
        "CreateUserRoleMappingsTable.sql",
        // Creates ID-keyed role-to-permission mappings with unique role/permission pairs.
        "CreateRolePermissionMappingsTable.sql",
        // Creates expiring, single-use account setup token storage.
        "CreateInvitationTokensTable.sql",
        // Creates user activity audit storage and its indexes.
        "CreateUserActivityLogsTable.sql",
        // Seeds fixed UUIDs for roles/permissions and assigns permissions by UUID.
        "SeedIdentityRolesPermissions.sql"
    ];
}
