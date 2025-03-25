namespace TicketTrail.Services.Documents.Models;

public class YearlyReportDataModel
{
    public int Year { get; set; }
    public int Month { get; set; }
    public int AllTasks { get; set; }
    public string? Type { get; set; } = "None";
}