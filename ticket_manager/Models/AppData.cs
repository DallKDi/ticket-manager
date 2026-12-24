namespace TicketManager.Models;

public class AppData
{
    public List<Ticket> Tickets { get; set; } = new();

    public List<User> Users { get; set; } = new();

    public int NextTicketId { get; set; } = 1;

    public int NextUserId { get; set; } = 1;

    public int NextCommentId { get; set; } = 1;
}
