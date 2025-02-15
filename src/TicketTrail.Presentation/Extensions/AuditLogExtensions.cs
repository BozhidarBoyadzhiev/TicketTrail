using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using TicketTrail.Data;
using TicketTrail.Presentation.Models;

namespace TicketTrail.Presentation.Extensions;

public static class AuditLogExtensions
{
    private static readonly Dictionary<string, string> KeyTranslations = new()
    {
        { "Title", @Common.Ticket.TitleHeaderText },
        { "Description", @Common.Project.ProjectDescriptionTitleText },
        { "Status", @Common.Ticket.StatusHeaderText },
        { "Priority", @Common.Ticket.PriorityHeaderText },
        { "Name", @Common.Project.NameHeaderTableText },
        { "AssignedUsers", @Common.Ticket.AssignedUsersText },
    };

    public static List<ProjectUpdateInfoViewModel> ToProjectUpdateInfo(this IEnumerable<AuditLog> auditLogs)
    {
        return auditLogs.Select(log => new ProjectUpdateInfoViewModel
        {
            UpdatedOn = log.Timestamp,
            UpdatedBy = log.UserEmail!,
            Changes = FormatChanges(log.Changes, log.ActionType!, log.Url, log.TargetedId),
            ActionType = log.ActionType!,
            Url = log.Url!,
        }).ToList();
    }

    private static string FormatChanges(string? jsonChanges, string action, string? url, string? targetedId)
    {
        if (string.IsNullOrEmpty(jsonChanges))
        {
            return DetermineActionText(action, url, targetedId);
        }

        try
        {
            var changedParts = new List<string>();

            if (action.Contains("Update"))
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
                    foreach (var key in changes.Before.Keys)
                    {
                        if (changes.Before[key] != changes.After[key])
                        {
                            string translatedKey = KeyTranslations.ContainsKey(key) ? KeyTranslations[key] : key;
                            if (translatedKey == @Common.Project.ProjectDescriptionTitleText && (url!.Contains("ticket") || url!.Contains("project")))
                            {
                                changedParts.Add($"{translatedKey}: {changes.Before[key]} <span style='font-size:25px;'>&#8595;</span> {changes.After[key]}");
                            }
                            else
                            {
                                changedParts.Add($"{translatedKey}: {changes.Before[key]} -> <b>{changes.After[key]}</b>");
                            }
                        }
                    }
                }

                if (!changedParts.Any() && changes != null)
                {
                    return DetermineActionText(action, url, targetedId);
                }

                return string.Join("<br/>", changedParts);
            }
            else if (action.Contains("Create"))
            {
                var changes = JsonConvert.DeserializeAnonymousType(
                    jsonChanges,
                    new { After = new Dictionary<string, string>() });

                if (changes != null)
                {
                    foreach (var key in changes!.After.Keys)
                    {
                        string translatedKey = KeyTranslations.ContainsKey(key) ? KeyTranslations[key] : key;
                        changedParts.Add($"{translatedKey}: {changes.After[key]}");
                    }
                }

                return string.Join("<br/>", changedParts);
            }
            else if (action.Contains("Delete"))
            {
                var deletedData = JsonConvert.DeserializeObject<Dictionary<string, string>>(jsonChanges);
                if (deletedData != null)
                {
                    return string.Join("<br/>", deletedData.Select(kv =>
                    {
                        string translatedKey = KeyTranslations.ContainsKey(kv.Key) ? KeyTranslations[kv.Key] : kv.Key;
                        return $"{translatedKey}: <b>{kv.Value}</b>";
                    }));
                }
            }

            return DetermineActionText(action, url, targetedId);
        }
        catch
        {
            return DetermineActionText(action, url, targetedId);
        }
    }

    private static string DetermineActionText(string action, string? url, string? targetedId)
    {
        if (string.IsNullOrEmpty(url))
        {
            return @Common.Ticket.DefaultActionText;
        }

        if (url.Contains("tickets"))
        {
            return action switch
            {
                "Create" => string.Format(@Common.Ticket.CreatedTicketText, $"#{targetedId}"),
                "Update" => string.Format(@Common.Ticket.UpdatedTicketText, $"#{targetedId}"),
                "Delete" => string.Format(@Common.Ticket.DeletedTicketText, $"#{targetedId}"),
                _ => @Common.Ticket.DefaultActionText,
            };
        }
        else if (url.Contains("comments"))
        {
            return action switch
            {
                "Create" => @Common.Ticket.CreatedCommentText,
                "Update" => @Common.Ticket.UpdatedCommentText,
                "Delete" => @Common.Ticket.DeletedCommentText,
                _ => @Common.Ticket.DefaultActionText,
            };
        }
        else
        {
            return action switch
            {
                "Create" => @Common.Project.CreatedProjectText,
                "Update" => @Common.Project.UpdatedProjectDetailsText,
                _ => @Common.Ticket.DefaultActionText,
            };
        }
    }
}