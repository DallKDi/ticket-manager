using TicketManager.Models;

namespace TicketManager.Storage;

public interface IDataStorage
{
    AppData Load();

    void Save(AppData data);
}

