using TicketManager.Enums;
using TicketManager.Models;

namespace TicketManager.Services;

public class TicketService
{
    private readonly AppData _data;

    public TicketService(AppData data)
    {
        _data = data;
    }

    public Ticket CreateTicket(
        string title,
        string description,
        int authorId,
        TicketPriority priority = TicketPriority.Medium)
    {
        ValidateTicket(title, description, priority);

        if (!_data.Users.Any(user => user.Id == authorId))
        {
            throw new ArgumentException("Автор заявки не найден.");
        }

        DateTime now = DateTime.UtcNow;

        Ticket ticket = new()
        {
            Id = _data.NextTicketId++,
            Title = title.Trim(),
            Description = description.Trim(),
            AuthorId = authorId,
            Status = TicketStatus.Open,
            Priority = priority,
            CreatedAt = now,
            UpdatedAt = now
        };

        _data.Tickets.Add(ticket);

        return ticket;
    }

    public IReadOnlyList<Ticket> GetAllTickets()
    {
        return _data.Tickets.AsReadOnly();
    }

    public Ticket? FindTicket(int id)
    {
        return _data.Tickets.FirstOrDefault(ticket => ticket.Id == id);
    }

    public List<Ticket> FindTicket(string title)
    {
        return _data.Tickets
            .Where(ticket => ticket.Title.Contains(
                title, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public void UpdateTicket(
        int id,
        string title,
        string description,
        TicketPriority priority)
    {
        Ticket ticket = GetRequiredTicket(id);

        ValidateTicket(title, description, priority);

        ticket.Title = title.Trim();
        ticket.Description = description.Trim();
        ticket.Priority = priority;
        ticket.UpdatedAt = DateTime.UtcNow;
    }

    public void DeleteTicket(int id)
    {
        Ticket ticket = GetRequiredTicket(id);

        _data.Tickets.Remove(ticket);
    }

    public void AssignTicket(int ticketId, int assigneeId)
    {
        Ticket ticket = GetRequiredTicket(ticketId);

        User user = _data.Users.FirstOrDefault(user => user.Id == assigneeId)
            ?? throw new ArgumentException("Исполнитель не найден.");

        if (user.Role != UserRole.SupportAgent &&
            user.Role != UserRole.Administrator)
        {
            throw new InvalidOperationException(
                "Пользователь не может быть исполнителем.");
        }

        ticket.AssigneeId = assigneeId;
        ticket.UpdatedAt = DateTime.UtcNow;
    }

    public void ChangeStatus(int ticketId, TicketStatus newStatus)
    {
        Ticket ticket = GetRequiredTicket(ticketId);

        bool isAllowed = ticket.Status switch
        {
            TicketStatus.Open =>
                newStatus == TicketStatus.InProgress,

            TicketStatus.InProgress =>
                newStatus == TicketStatus.Open ||
                newStatus == TicketStatus.Resolved,

            TicketStatus.Resolved =>
                newStatus == TicketStatus.InProgress ||
                newStatus == TicketStatus.Closed,

            TicketStatus.Closed => false,

            _ => false
        };

        if (!isAllowed)
        {
            throw new InvalidOperationException(
                $"Недопустимый переход: {ticket.Status} → {newStatus}.");
        }

        if (newStatus == TicketStatus.InProgress &&
            ticket.AssigneeId is null)
        {
            throw new InvalidOperationException(
                "Сначала необходимо назначить исполнителя.");
        }

        DateTime now = DateTime.UtcNow;

        ticket.Status = newStatus;
        ticket.UpdatedAt = now;

        if (newStatus == TicketStatus.Resolved)
        {
            ticket.ResolvedAt = now;
        }
        else if (newStatus != TicketStatus.Closed)
        {
            ticket.ResolvedAt = null;
        }
    }

    public Comment AddComment(int ticketId, int authorId, string text)
    {
        Ticket ticket = GetRequiredTicket(ticketId);

        if (!_data.Users.Any(user => user.Id == authorId))
        {
            throw new ArgumentException("Автор комментария не найден.");
        }

        if (string.IsNullOrWhiteSpace(text))
        {
            throw new ArgumentException("Комментарий не может быть пустым.");
        }

        Comment comment = new()
        {
            Id = _data.NextCommentId++,
            TicketId = ticketId,
            AuthorId = authorId,
            Text = text.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        ticket.Comments.Add(comment);
        ticket.UpdatedAt = DateTime.UtcNow;

        return comment;
    }

    public List<Ticket> FilterTickets(
        TicketStatus? status = null,
        TicketPriority? priority = null)
    {
        return _data.Tickets
            .Where(ticket =>
                (status == null || ticket.Status == status) &&
                (priority == null || ticket.Priority == priority))
            .ToList();
    }

    private Ticket GetRequiredTicket(int id)
    {
        return FindTicket(id)
            ?? throw new KeyNotFoundException($"Заявка №{id} не найдена.");
    }

    private static void ValidateTicket(
        string title,
        string description,
        TicketPriority priority)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Заголовок не может быть пустым.");
        }

        if (title.Trim().Length > 150)
        {
            throw new ArgumentException(
                "Заголовок не должен превышать 150 символов.");
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            throw new ArgumentException("Описание не может быть пустым.");
        }

        if (description.Trim().Length > 2000)
        {
            throw new ArgumentException(
                "Описание не должно превышать 2000 символов.");
        }

        if (!Enum.IsDefined(priority))
        {
            throw new ArgumentException("Некорректный приоритет заявки.");
        }
    }
}
