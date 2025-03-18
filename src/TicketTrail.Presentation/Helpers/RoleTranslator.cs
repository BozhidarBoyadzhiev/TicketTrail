using TicketTrail.Common;

namespace TicketTrail.Presentation.Helpers;

public static class RoleTranslator
{
    public static string TranslateRole(string role)
    {
        if (role == T.AdminValue)
        {
            return T.AdminText;
        }

        if (role == T.DeveloperValue)
        {
            return T.DeveloperText;
        }

        if (role == T.QATesterValue)
        {
            return T.QATesterText;
        }

        if (role == T.ProjectManagerValue)
        {
            return T.ProjectManagerText;
        }

        return role;
    }
}