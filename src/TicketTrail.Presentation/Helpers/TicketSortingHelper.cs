using System;
using System.Collections.Generic;
using System.Linq;
using TicketTrail.Common;
using TicketTrail.Presentation.Models;

namespace TicketTrail.Presentation.Helpers;

public static class TicketSortingHelper
{
    private static readonly Dictionary<string, int> PriorityOrder = new()
    {
        { Ticket.HighText, 1 },
        { Ticket.MediumText, 2 },
        { Ticket.LowText, 3 },
    };

    private static readonly Dictionary<string, int> StatusOrder = new()
    {
        { Ticket.OpenText, 1 },
        { Ticket.InProgressText, 2 },
        { Ticket.ClosedText, 3 },
    };

    public static List<TicketViewModel> GetPriorityTasks(IList<Data.Ticket> tickets)
    {
        return tickets
            .Select(MapToViewModel)
            .Where(t => t.Status != Ticket.ClosedText)
            .OrderBy(t => PriorityOrder!.GetValueOrDefault(t.Priority, int.MaxValue))
            .ThenBy(t => StatusOrder!.GetValueOrDefault(t.Status, int.MaxValue))
            .ThenByDescending(t => t.DueTo ?? DateTime.MaxValue)
            .Take(5)
            .ToList();
    }

    public static List<TicketViewModel> MapTicketsToViewModels(IEnumerable<Data.Ticket> tickets)
    {
        return tickets.Select(MapToViewModel).ToList();
    }

    private static TicketViewModel MapToViewModel(Data.Ticket ticket)
    {
        return new TicketViewModel
        {
            TicketId = ticket.Id,
            TicketName = ticket.Title,
            ProjectName = ticket.Project!.Name,
            Priority = ticket.Priority,
            Status = ticket.Status,
            DueTo = ticket.DueTo,
            UpdatedOn = ticket.UpdatedOn,
        };
    }
}