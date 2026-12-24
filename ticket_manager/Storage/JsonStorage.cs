using System.Text.Json;
using System.Text.Json.Serialization;
using TicketManager.Models;

namespace TicketManager.Storage;

public class JsonStorage : IDataStorage
{
    private readonly string _filePath;

    private readonly JsonSerializerOptions _options = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new JsonStringEnumConverter(allowIntegerValues: false) }
    };

    public JsonStorage(string filePath)
    {
        _filePath = Path.GetFullPath(filePath);
    }

    public AppData Load()
    {
        try
        {
            string json = File.ReadAllText(_filePath);

            AppData data = JsonSerializer.Deserialize<AppData>(json, _options)
                ?? throw new JsonException("Не удалось загрузить данные.");

            if (data.Tickets is null ||
                data.Users is null ||
                data.Tickets.Any(ticket => ticket is null || ticket.Comments is null) ||
                data.Users.Any(user => user is null))
            {
                throw new JsonException("Некорректная структура данных.");
            }

            return data;
        }
        catch (FileNotFoundException)
        {
            return new AppData();
        }
        catch (DirectoryNotFoundException)
        {
            return new AppData();
        }
    }

    public void Save(AppData data)
    {
        string json = JsonSerializer.Serialize(data, _options);

        Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);

        string temporaryPath = _filePath + ".tmp";

        File.WriteAllText(temporaryPath, json);
        File.Move(temporaryPath, _filePath, overwrite: true);
    }
}
