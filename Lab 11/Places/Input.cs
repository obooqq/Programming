namespace Places;

public static class Input
{
    public static string ReadText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var text = Console.ReadLine();
            if (text == null)
                throw new EndOfStreamException();
            if (!string.IsNullOrWhiteSpace(text))
                return text.Trim();

            Console.WriteLine("Введите непустой текст.");
        }
    }

    public static int ReadNumber(string prompt, int min, int max)
    {
        while (true)
        {
            var text = ReadText(prompt);
            if (int.TryParse(text, out var number) && number >= min && number <= max)
                return number;

            Console.WriteLine($"Введите целое число от {min} до {max}.");
        }
    }

    internal static int RequireRange(int value, int min, int max)
    {
        if (value < min || value > max)
            throw new ArgumentOutOfRangeException(nameof(value), $"Допустимый диапазон: {min}–{max}.");

        return value;
    }

    internal static string RequireText(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Текст не должен быть пустым.", nameof(value));

        return value.Trim();
    }
}