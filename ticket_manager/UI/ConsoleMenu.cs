using System.Text.Json;
using TicketManager.Enums;
using TicketManager.Models;
using TicketManager.Services;
using TicketManager.Storage;

namespace TicketManager.UI;

public class ConsoleMenu
{
    private readonly AppData _data;
    private readonly IDataStorage _storage;
    private readonly TicketService _ticketService;
    private readonly UserService _userService;
    private readonly StatisticsService _statisticsService;

    public ConsoleMenu(AppData data, IDataStorage storage)
    {
        _data = data;
        _storage = storage;
        _ticketService = new TicketService(data);
        _userService = new UserService(data);
        _statisticsService = new StatisticsService(data);
    }

    public void Run()
    {
        Console.WriteLine("Добро пожаловать в TicketManager!");

        while (true)
        {
            ShowMenu();

            Console.Write("Выберите действие: ");

            string? choice = Console.ReadLine();

            if (choice is null)
            {
                return;
            }

            try
            {
                switch (choice.Trim())
                {
                    case "1":
                        CreateUser();
                        break;

                    case "2":
                        ShowUsers(_userService.GetAllUsers());
                        break;

                    case "3":
                        FindUser();
                        break;

                    case "4":
                        CreateTicket();
                        break;

                    case "5":
                        ShowTickets(_ticketService.GetAllTickets());
                        break;

                    case "6":
                        FindTicketById();
                        break;

                    case "7":
                        FindTicketByTitle();
                        break;

                    case "8":
                        UpdateTicket();
                        break;

                    case "9":
                        DeleteTicket();
                        break;

                    case "10":
                        AssignTicket();
                        break;

                    case "11":
                        ChangeStatus();
                        break;

                    case "12":
                        AddComment();
                        break;

                    case "13":
                        FilterTickets();
                        break;

                    case "14":
                        ShowStatistics();
                        break;

                    case "15":
                        Save();
                        break;

                    case "0":
                        Save();
                        Console.WriteLine("Работа приложения завершена.");
                        return;

                    default:
                        Console.WriteLine("Некорректный пункт меню.");
                        break;
                }
            }
            catch (EndOfStreamException)
            {
                return;
            }
            catch (Exception ex) when (
                ex is ArgumentException ||
                ex is InvalidOperationException ||
                ex is KeyNotFoundException ||
                ex is IOException ||
                ex is UnauthorizedAccessException ||
                ex is JsonException)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }

    private static void ShowMenu()
    {
        Console.WriteLine();
        Console.WriteLine("======================================");
        Console.WriteLine("             TICKET MANAGER");
        Console.WriteLine("======================================");
        Console.WriteLine("1.  Создать пользователя");
        Console.WriteLine("2.  Просмотреть пользователей");
        Console.WriteLine("3.  Найти пользователя");
        Console.WriteLine("4.  Создать заявку");
        Console.WriteLine("5.  Просмотреть все заявки");
        Console.WriteLine("6.  Найти заявку по ID");
        Console.WriteLine("7.  Найти заявку по заголовку");
        Console.WriteLine("8.  Редактировать заявку");
        Console.WriteLine("9.  Удалить заявку");
        Console.WriteLine("10. Назначить исполнителя");
        Console.WriteLine("11. Изменить статус заявки");
        Console.WriteLine("12. Добавить комментарий");
        Console.WriteLine("13. Фильтровать заявки");
        Console.WriteLine("14. Просмотреть статистику");
        Console.WriteLine("15. Сохранить данные");
        Console.WriteLine("0.  Выйти");
        Console.WriteLine("======================================");
    }

    private void CreateUser()
    {
        string fullName = InputReader.ReadText("ФИО: ");
        string email = InputReader.ReadText("Email: ");
        UserRole role = InputReader.ReadEnum<UserRole>("Роль:");

        User user = _userService.CreateUser(fullName, email, role);

        Save();

        Console.WriteLine($"Пользователь №{user.Id} создан.");
    }

    private static void ShowUsers(IEnumerable<User> users)
    {
        if (!users.Any())
        {
            Console.WriteLine("Пользователи отсутствуют.");
            return;
        }

        foreach (User user in users)
        {
            Console.WriteLine(
                $"#{user.Id} | {user.FullName} | {user.Email} | {user.Role}");
        }
    }

    private void FindUser()
    {
        int id = InputReader.ReadPositiveInt("ID пользователя: ");

        User user = _userService.FindUser(id)
            ?? throw new KeyNotFoundException("Пользователь не найден.");

        ShowUsers(new[] { user });
    }

    private void CreateTicket()
    {
        if (_userService.GetAllUsers().Count == 0)
        {
            Console.WriteLine("Сначала создайте пользователя.");
            return;
        }

        ShowUsers(_userService.GetAllUsers());

        int authorId = InputReader.ReadPositiveInt("ID автора: ");
        string title = InputReader.ReadText("Заголовок: ");
        string description = InputReader.ReadText("Описание: ");

        TicketPriority priority =
            InputReader.ReadEnum<TicketPriority>("Приоритет:");

        Ticket ticket = _ticketService.CreateTicket(
            title, description, authorId, priority);

        Save();

        Console.WriteLine($"Заявка №{ticket.Id} создана.");
    }

    private void ShowTickets(IEnumerable<Ticket> tickets)
    {
        if (!tickets.Any())
        {
            Console.WriteLine("Заявки не найдены.");
            return;
        }

        foreach (Ticket ticket in tickets)
        {
            ShowTicket(ticket);
        }
    }

    private void ShowTicket(Ticket ticket)
    {
        string author = _userService.FindUser(ticket.AuthorId)?.FullName
            ?? "Неизвестный пользователь";

        string assignee = ticket.AssigneeId.HasValue
            ? _userService.FindUser(ticket.AssigneeId.Value)?.FullName
                ?? "Неизвестный пользователь"
            : "Не назначен";

        Console.WriteLine();
        Console.WriteLine($"Заявка #{ticket.Id}");
        Console.WriteLine($"Заголовок: {ticket.Title}");
        Console.WriteLine($"Описание: {ticket.Description}");
        Console.WriteLine($"Автор: {author}");
        Console.WriteLine($"Исполнитель: {assignee}");
        Console.WriteLine($"Статус: {ticket.Status}");
        Console.WriteLine($"Приоритет: {ticket.Priority}");
        Console.WriteLine($"Создана: {ticket.CreatedAt.ToLocalTime():dd.MM.yyyy HH:mm}");
        Console.WriteLine($"Обновлена: {ticket.UpdatedAt.ToLocalTime():dd.MM.yyyy HH:mm}");

        if (ticket.ResolvedAt.HasValue)
        {
            Console.WriteLine(
                $"Решена: {ticket.ResolvedAt.Value.ToLocalTime():dd.MM.yyyy HH:mm}");
        }

        Console.WriteLine($"Комментарии ({ticket.Comments.Count}):");

        foreach (Comment comment in ticket.Comments)
        {
            string commentAuthor =
                _userService.FindUser(comment.AuthorId)?.FullName
                ?? "Неизвестный пользователь";

            Console.WriteLine($"  {commentAuthor}: {comment.Text}");
        }

        Console.WriteLine("--------------------------------------");
    }

    private void FindTicketById()
    {
        int id = InputReader.ReadPositiveInt("ID заявки: ");

        Ticket ticket = _ticketService.FindTicket(id)
            ?? throw new KeyNotFoundException("Заявка не найдена.");

        ShowTicket(ticket);
    }

    private void FindTicketByTitle()
    {
        string title = InputReader.ReadText("Введите заголовок: ");

        ShowTickets(_ticketService.FindTicket(title));
    }

    private void UpdateTicket()
    {
        int id = InputReader.ReadPositiveInt("ID заявки: ");
        string title = InputReader.ReadText("Новый заголовок: ");
        string description = InputReader.ReadText("Новое описание: ");

        TicketPriority priority =
            InputReader.ReadEnum<TicketPriority>("Новый приоритет:");

        _ticketService.UpdateTicket(id, title, description, priority);

        Save();

        Console.WriteLine("Заявка обновлена.");
    }

    private void DeleteTicket()
    {
        int id = InputReader.ReadPositiveInt("ID заявки: ");

        string confirmation =
            InputReader.ReadText("Удалить заявку? (y/n): ");

        if (!confirmation.Equals("y", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("Удаление отменено.");
            return;
        }

        _ticketService.DeleteTicket(id);

        Save();

        Console.WriteLine("Заявка удалена.");
    }

    private void AssignTicket()
    {
        List<User> agents = _userService.GetSupportAgents();

        if (agents.Count == 0)
        {
            Console.WriteLine("Нет доступных исполнителей.");
            return;
        }

        ShowUsers(agents);

        int ticketId = InputReader.ReadPositiveInt("ID заявки: ");
        int assigneeId = InputReader.ReadPositiveInt("ID исполнителя: ");

        _ticketService.AssignTicket(ticketId, assigneeId);

        Save();

        Console.WriteLine("Исполнитель назначен.");
    }

    private void ChangeStatus()
    {
        int ticketId = InputReader.ReadPositiveInt("ID заявки: ");

        TicketStatus status =
            InputReader.ReadEnum<TicketStatus>("Новый статус:");

        _ticketService.ChangeStatus(ticketId, status);

        Save();

        Console.WriteLine("Статус изменён.");
    }

    private void AddComment()
    {
        int ticketId = InputReader.ReadPositiveInt("ID заявки: ");
        int authorId = InputReader.ReadPositiveInt("ID автора: ");
        string text = InputReader.ReadText("Комментарий: ");

        _ticketService.AddComment(ticketId, authorId, text);

        Save();

        Console.WriteLine("Комментарий добавлен.");
    }

    private void FilterTickets()
    {
        TicketStatus? status =
            InputReader.ReadOptionalEnum<TicketStatus>("Статус:");

        TicketPriority? priority =
            InputReader.ReadOptionalEnum<TicketPriority>("Приоритет:");

        ShowTickets(_ticketService.FilterTickets(status, priority));
    }

    private void ShowStatistics()
    {
        Console.WriteLine(
            $"Всего заявок: {_statisticsService.GetTotalCount()}");

        Console.WriteLine("По статусам:");

        foreach (var item in _statisticsService.GetCountByStatus())
        {
            Console.WriteLine($"  {item.Key}: {item.Value}");
        }

        Console.WriteLine("По приоритетам:");

        foreach (var item in _statisticsService.GetCountByPriority())
        {
            Console.WriteLine($"  {item.Key}: {item.Value}");
        }

        TimeSpan? average = _statisticsService.GetAverageResolutionTime();

        Console.WriteLine(average.HasValue
            ? $"Среднее время решения: {average.Value.TotalMinutes:F2} мин."
            : "Нет решённых заявок.");
    }

    private void Save()
    {
        _storage.Save(_data);

        Console.WriteLine("Данные сохранены.");
    }
}
