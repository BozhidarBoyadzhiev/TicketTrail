namespace TicketTrail.Services.Identity.Constants;

public static class DefaultRoles
{
    public const string Admin = "Admin";
    public const string ProjectManager = "ProjectManager";
    public const string QaTester = "QaTester";
    public const string User = "Developer";

    public static readonly string[] List = [Admin, ProjectManager, QaTester, User];
}