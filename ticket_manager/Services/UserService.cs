using System.Net.Mail;
using TicketManager.Enums;
using TicketManager.Models;

namespace TicketManager.Services;

public class UserService
{
    private readonly AppData _data;

    public UserService(AppData data)
    {
        _data = data;
    }

    public User CreateUser(string fullName, string email, UserRole role)
    {
        if (string.IsNullOrWhiteSpace(fullName))
        {
            throw new ArgumentException("Имя пользователя не может быть пустым.");
        }

        if (!MailAddress.TryCreate(email, out _))
        {
            throw new ArgumentException("Некорректный email.");
        }

        if (!Enum.IsDefined(role))
        {
            throw new ArgumentException("Некорректная роль пользователя.");
        }

        if (_data.Users.Any(user =>
            user.Email.Equals(email, StringComparison.OrdinalIgnoreCase)))
        {
            throw new ArgumentException("Пользователь с таким email уже существует.");
        }

        User user = new()
        {
            Id = _data.NextUserId++,
            FullName = fullName.Trim(),
            Email = email.Trim(),
            Role = role
        };

        _data.Users.Add(user);

        return user;
    }

    public IReadOnlyList<User> GetAllUsers()
    {
        return _data.Users.AsReadOnly();
    }

    public User? FindUser(int id)
    {
        return _data.Users.FirstOrDefault(user => user.Id == id);
    }

    public List<User> GetSupportAgents()
    {
        return _data.Users
            .Where(user => user.Role == UserRole.SupportAgent ||
                           user.Role == UserRole.Administrator)
            .ToList();
    }
}
