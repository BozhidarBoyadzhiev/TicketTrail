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
        { "Severity", @Common.Incident.SeverityHeaderText },
        { "ResolvedOn", @Common.Incident.ResolvedOnHeaderText },
        { "Resolution", @Common.Incident.ResolutionHeaderText },
    };

    private static readonly HashSet<string> IgnoredFields = new()
    {
        "ProjectId", "TicketCount", "IncidentCount",
        "CurrentPage", "TotalPages", "HasPreviousPage", "HasNextPage",
        "Id", "CreatedOn", "CreatedBy", "UpdatedOn", "UpdatedBy",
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
                        Before = new Dictionary<string, object>(),
                        After = new Dictionary<string, object>(),
                    });

                if (changes != null)
                {
                    var relevantKeys = changes.Before.Keys
                        .Where(key => changes.After.ContainsKey(key) && !IgnoredFields.Contains(key))
                        .ToList();

                    foreach (var key in relevantKeys)
                    {
                        string beforeValue = changes.Before[key]?.ToString() ?? string.Empty;
                        string afterValue = changes.After[key]?.ToString() ?? string.Empty;

                        if (beforeValue != afterValue)
                        {
                            string translatedKey = KeyTranslations.ContainsKey(key) ? KeyTranslations[key] : key;

                            if (translatedKey == @Common.Project.ProjectDescriptionTitleText &&
                                (url!.Contains("ticket") || url!.Contains("project") || url!.Contains("incident")))
                            {
                                changedParts.Add($"{translatedKey}: {beforeValue} <span style='font-size:25px;'>&#8595;</span> {afterValue}");
                            }
                            else
                            {
                                changedParts.Add($"{translatedKey}: {beforeValue} -> <b>{afterValue}</b>");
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
                    new
                    {
                        Before = new Dictionary<string, object>(),
                        After = new Dictionary<string, object>(),
                    });

                if (changes != null)
                {
                    foreach (var key in changes.After.Keys.Where(k => !IgnoredFields.Contains(k)))
                    {
                        string value = changes.After[key]?.ToString() ?? string.Empty;
                        if (string.IsNullOrWhiteSpace(value))
                        {
                            continue;
                        }

                        string translatedKey = KeyTranslations.ContainsKey(key) ? KeyTranslations[key] : key;
                        changedParts.Add($"{translatedKey}: <b>{value}</b>");
                    }
                }

                if (!changedParts.Any())
                {
                    return DetermineActionText(action, url, targetedId);
                }

                return string.Join("<br/>", changedParts);
            }
            else if (action.Contains("Delete"))
            {
                var deleteChanges = JsonConvert.DeserializeAnonymousType(
                    jsonChanges,
                    new
                    {
                        Before = new Dictionary<string, object>(),
                        After = new Dictionary<string, object>(),
                    });

                if (deleteChanges != null)
                {
                    foreach (var key in deleteChanges.Before.Keys.Where(k => !IgnoredFields.Contains(k)))
                    {
                        string value = deleteChanges.Before[key]?.ToString() ?? string.Empty;
                        if (string.IsNullOrWhiteSpace(value))
                        {
                            continue;
                        }

                        string translatedKey = KeyTranslations.ContainsKey(key) ? KeyTranslations[key] : key;
                        changedParts.Add($"{translatedKey}: <b>{value}</b>");
                    }
                }

                if (!changedParts.Any())
                {
                    return DetermineActionText(action, url, targetedId);
                }

                return string.Join("<br/>", changedParts);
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
        else if (url.Contains("incident"))
        {
            return action switch
            {
                "Create" => @Common.Incident.CreatedIncidentText,
                "Update" => @Common.Incident.UpdatedIncidentText,
                "Delete" => @Common.Incident.DeletedIncidentText,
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