using System.Text.Json;
using TicketManager.Models;
using TicketManager.Storage;
using TicketManager.UI;

namespace TicketManager;

internal class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;

        string filePath = Path.Combine(
            Directory.GetCurrentDirectory(),
            "data",
            "ticket-manager.json");

        IDataStorage storage = new JsonStorage(filePath);

        try
        {
            AppData data = storage.Load();

            ConsoleMenu menu = new ConsoleMenu(data, storage);

            menu.Run();
        }
        catch (Exception ex) when (
            ex is IOException ||
            ex is UnauthorizedAccessException ||
            ex is JsonException)
        {
            Console.WriteLine($"Ошибка работы с хранилищем: {ex.Message}");
            Console.WriteLine("Приложение остановлено.");
        }
    }
}
