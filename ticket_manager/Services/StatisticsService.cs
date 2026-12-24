using TicketManager.Enums;
using TicketManager.Models;

namespace TicketManager.Services;

public class StatisticsService
{
    private readonly AppData _data;

    public StatisticsService(AppData data)
    {
        _data = data;
    }

    public int GetTotalCount()
    {
        return _data.Tickets.Count;
    }

    public Dictionary<TicketStatus, int> GetCountByStatus()
    {
        return Enum.GetValues<TicketStatus>()
            .ToDictionary(
                status => status,
                status => _data.Tickets.Count(ticket => ticket.Status == status));
    }

    public Dictionary<TicketPriority, int> GetCountByPriority()
    {
        return Enum.GetValues<TicketPriority>()
            .ToDictionary(
                priority => priority,
                priority => _data.Tickets.Count(ticket => ticket.Priority == priority));
    }

    public TimeSpan? GetAverageResolutionTime()
    {
        List<Ticket> resolvedTickets = _data.Tickets
            .Where(ticket => ticket.ResolvedAt.HasValue)
            .ToList();

        if (resolvedTickets.Count == 0)
        {
            return null;
        }

        double averageSeconds = resolvedTickets.Average(ticket =>
            (ticket.ResolvedAt!.Value - ticket.CreatedAt).TotalSeconds);

        return TimeSpan.FromSeconds(averageSeconds);
    }
}
