namespace TicketManager.UI;

public static class InputReader
{
    public static string ReadText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);

            string? value = Console.ReadLine();

            if (value is null)
            {
                throw new EndOfStreamException();
            }

            if (!string.IsNullOrWhiteSpace(value))
            {
                return value.Trim();
            }

            Console.WriteLine("Значение не может быть пустым.");
        }
    }

    public static int ReadPositiveInt(string prompt)
    {
        while (true)
        {
            string value = ReadText(prompt);

            if (int.TryParse(value, out int result) && result > 0)
            {
                return result;
            }

            Console.WriteLine("Введите положительное целое число.");
        }
    }

    public static T ReadEnum<T>(string prompt) where T : struct, Enum
    {
        T[] values = Enum.GetValues<T>();

        Console.WriteLine(prompt);

        for (int i = 0; i < values.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {values[i]}");
        }

        while (true)
        {
            int choice = ReadPositiveInt("Выберите значение: ");

            if (choice <= values.Length)
            {
                return values[choice - 1];
            }

            Console.WriteLine("Некорректный вариант.");
        }
    }

    public static T? ReadOptionalEnum<T>(string prompt) where T : struct, Enum
    {
        T[] values = Enum.GetValues<T>();

        Console.WriteLine(prompt);
        Console.WriteLine("0. Все значения");

        for (int i = 0; i < values.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {values[i]}");
        }

        while (true)
        {
            string input = ReadText("Выберите значение: ");

            if (int.TryParse(input, out int choice) &&
                choice >= 0 &&
                choice <= values.Length)
            {
                return choice == 0 ? null : values[choice - 1];
            }

            Console.WriteLine("Некорректный вариант.");
        }
    }
}
