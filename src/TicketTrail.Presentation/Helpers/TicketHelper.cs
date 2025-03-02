using System;
using System.Collections.Generic;
using System.IO;
using TicketTrail.Common;

namespace TicketTrail.Presentation.Helpers;

public static class TicketHelper
{
    public static Dictionary<string, string> StatusColors => new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        { Ticket.OpenText, "success" },
        { Ticket.InProgressText, "warning" },
        { Ticket.ClosedText, "danger" },
        { Incident.OpenText, "success" },
        { Incident.ClosedText, "danger" },
    };

    public static Dictionary<string, string> PriorityColors => new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        { Ticket.LowText, "secondary" },
        { Ticket.MediumText, "warning" },
        { Ticket.HighText, "danger" },
        { Incident.LowText, "secondary" },
        { Incident.MediumText, "warning" },
        { Incident.CriticalText, "danger" },
    };

    public static TimeZoneInfo BulgarianTimeZone => TimeZoneInfo.FindSystemTimeZoneById("FLE Standard Time");

    public static string GetFileIcon(string fileName)
    {
        if (string.IsNullOrEmpty(fileName))
        {
            return "/images/file-types/file.png";
        }

        string extension = Path.GetExtension(fileName)?.TrimStart('.').ToLowerInvariant() ?? string.Empty;

        string iconPath = extension switch
        {
            "pdf" => "pdf.png",
            "doc" or "docx" => "doc.png",
            "xls" or "xlsx" => "xls.png",
            "txt" => "txt.png",
            "png" => "png.png",
            "jpg" or "jpeg" => "jpg.png",
            "gif" => "gif.png",
            "zip" => "zip.png",
            "rar" => "rar.png",
            "mp3" => "mp3.png",
            "mp4" => "mp4.png",
            _ => "file.png",
        };

        return $"/images/file-types/{iconPath}";
    }
}