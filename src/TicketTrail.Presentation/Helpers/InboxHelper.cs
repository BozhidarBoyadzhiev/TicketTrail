using System.Collections.Generic;
using System.Linq;

namespace TicketTrail.Presentation.Helpers;

public class InboxHelper
{
    public static string GetColumnClass(int totalIncidents, int position)
    {
        return totalIncidents switch
        {
            3 => "col-md-4",
            2 when position == 0 => "col-md-4 offset-md-2",
            2 => "col-md-4",
            1 => "col-md-4",
            _ => "col-md-4",
        };
    }

    public static IEnumerable<IEnumerable<T>> SplitIntoRows<T>(
        IEnumerable<T> source,
        int firstRowCount = 3)
    {
        var items = source.ToList();
        var firstRow = items.Take(firstRowCount);
        var secondRow = items.Skip(firstRowCount);

        return new[] { firstRow, secondRow };
    }
}