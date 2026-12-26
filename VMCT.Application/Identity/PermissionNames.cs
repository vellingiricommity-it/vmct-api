namespace VMCT.Application.Identity;

public static class PermissionNames
{
    public const string FundraisingView = "Fundraising.View";
    public const string FundraisingCreate = "Fundraising.Create";
    public const string FundraisingEdit = "Fundraising.Edit";
    public const string FundraisingDelete = "Fundraising.Delete";
    public const string FundraisingExport = "Fundraising.Export";
    public const string ExpensesView = "Expenses.View";
    public const string ExpensesCreate = "Expenses.Create";
    public const string ExpensesEdit = "Expenses.Edit";
    public const string ExpensesDelete = "Expenses.Delete";
    public const string ExpensesExport = "Expenses.Export";
    public const string ReportsView = "Reports.View";
    public const string ReportsExport = "Reports.Export";
    public const string AnnouncementsView = "Announcements.View";
    public const string AnnouncementsManage = "Announcements.Manage";
    public const string UsersView = "Users.View";
    public const string UsersAdd = "Users.Add";
    public const string UsersEdit = "Users.Edit";
    public const string UsersDelete = "Users.Delete";
    public const string UsersAssignRoles = "Users.AssignRoles";

    public static readonly string[] All =
    [
        FundraisingView, FundraisingCreate, FundraisingEdit, FundraisingDelete, FundraisingExport,
        ExpensesView, ExpensesCreate, ExpensesEdit, ExpensesDelete, ExpensesExport,
        ReportsView, ReportsExport,
        AnnouncementsView, AnnouncementsManage,
        UsersView, UsersAdd, UsersEdit, UsersDelete, UsersAssignRoles
    ];
}
