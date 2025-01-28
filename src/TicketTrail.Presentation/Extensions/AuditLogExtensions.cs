using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using TicketTrail.Data;
using TicketTrail.Presentation.Models;

namespace TicketTrail.Presentation.Extensions;

public static class AuditLogExtensions
{
    public static List<ProjectUpdateInfoViewModel> ToProjectUpdateInfo(this IEnumerable<AuditLog> auditLogs)
    {
        return auditLogs.Select(log => new ProjectUpdateInfoViewModel
        {
            UpdatedOn = log.Timestamp,
            UpdatedBy = log.UserEmail,
            Changes = FormatChanges(log.Changes, log.ActionType!),
        }).ToList();
    }

    private static string FormatChanges(string? jsonChanges, string action)
    {
        if (string.IsNullOrEmpty(jsonChanges))
        {
            return action == "Create"
                ? @Common.Project.CreatedProjectText
                : @Common.Project.UpdatedProjectDetailsText;
        }

        try
        {
            var changedParts = new List<string>();

            if (action == "Update")
            {
                var changes = JsonConvert.DeserializeAnonymousType(
                    jsonChanges,
                    new
                    {
                        Before = new Dictionary<string, string>(),
                        After = new Dictionary<string, string>(),
                    });

                if (changes != null)
                {
                    if (changes.Before.TryGetValue("Name", out var oldName) &&
                        changes.After.TryGetValue("Name", out var newName) &&
                        oldName != newName)
                    {
                        changedParts.Add(string.Format(@Common.Project.NameUpdatedToText, oldName, newName));
                    }

                    if (changes.Before.TryGetValue("Description", out var oldDescription) &&
                        changes.After.TryGetValue("Description", out var newDescription) &&
                        oldDescription != newDescription)
                    {
                        changedParts.Add(string.Format(@Common.Project.DescriptionUpdatedText, oldDescription, newDescription));
                    }
                }
            }
            else
            {
                var changes = JsonConvert.DeserializeAnonymousType(
                    jsonChanges,
                    new { After = new Dictionary<string, string>() });

                if (changes?.After != null)
                {
                    if (changes.After.TryGetValue("Name", out var name) && !string.IsNullOrEmpty(name))
                    {
                        changedParts.Add(string.Format(@Common.Project.NameWithValueText, name));
                    }

                    if (changes.After.TryGetValue("Description", out var description) && !string.IsNullOrEmpty(description))
                    {
                        changedParts.Add(string.Format(@Common.Project.DescriptionUpdatedText, description));
                    }
                }
            }

            if (changedParts.Any())
            {
                return string.Format(string.Join("<br/>", changedParts));
            }

            return action == "Create"
                ? @Common.Project.CreatedProjectText
                : @Common.Project.UpdatedProjectDetailsText;
        }
        catch
        {
            return action == "Create"
                ? @Common.Project.CreatedProjectText
                : @Common.Project.UpdatedProjectDetailsText;
        }
    }
}