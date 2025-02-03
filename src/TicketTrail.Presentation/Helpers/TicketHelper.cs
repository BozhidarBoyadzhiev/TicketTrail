using System;
using System.Collections.Generic;
using TicketTrail.Common;

namespace TicketTrail.Presentation.Helpers;

public static class TicketHelper
{
    public static Dictionary<string, string> StatusColors => new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        { Ticket.OpenText, "success" },
        { Ticket.InProgressText, "warning" },
        { Ticket.ClosedText, "danger" },
    };

    public static Dictionary<string, string> PriorityColors => new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        { Ticket.LowText, "secondary" },
        { Ticket.MediumText, "warning" },
        { Ticket.HighText, "danger" },
    };

    public static TimeZoneInfo BulgarianTimeZone => TimeZoneInfo.FindSystemTimeZoneById("FLE Standard Time");
}