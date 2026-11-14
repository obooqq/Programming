namespace Lab9;

class TimeUI
{
    public static void PrintTime(Time time)
    {
        Console.WriteLine(time.ToString());
    }

    private static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (input == null)
                throw new EndOfStreamException();
            if (int.TryParse(input, out int number) && number >= min && number <= max)
                return number;
            Console.WriteLine($"Введите целое число от {min} до {max}.");
        }
    }

    private static Time ReadTime()
    {
        int hours = ReadInt("Часы (0–35791394): ", 0, int.MaxValue / 60);
        int maxMinutes = 59;
        if (hours == int.MaxValue / 60)
            maxMinutes = int.MaxValue % 60;
        int minutes = ReadInt($"Минуты (0–{maxMinutes}): ", 0, maxMinutes);
        return new Time(hours, minutes);
    }

    public static Time ReadArrayElement(int index)
    {
        Console.WriteLine($"Элемент {index + 1}:");
        return ReadTime();
    }

    public static void Run()
    {
        try
        {
            while (true)
            {
                Console.WriteLine("\nПрактическая работа № 9, вариант 7");
                Console.WriteLine("1. Вычитание и операции со временем");
                Console.WriteLine("2. Массив объектов Time");
                Console.WriteLine("3. Демонстрация всех частей");
                Console.WriteLine("0. Выход");
                int choice = ReadInt("Выберите пункт: ", 0, 3);
                if (choice == 0) return;
                if (choice == 1) ShowOperations();
                else if (choice == 2) ShowArray();
                else ShowDemo();
            }
        }
        catch (EndOfStreamException)
        {
            Console.WriteLine("Ввод завершён.");
        }
    }

    private static void ShowOperations()
    {
        Console.WriteLine("Первое время:");
        Time first = ReadTime();
        Console.WriteLine("Второе время:");
        Time second = ReadTime();
        Console.Write("Вычитание статическим методом: ");
        PrintTime(Time.Subtract(first, second));
        Console.Write("Вычитание методом объекта: ");
        PrintTime(first.Subtract(second));
        try
        {
            Time increased = first;
            increased++;
            Console.WriteLine($"После ++: {increased}");
        }
        catch (ArgumentException ex) { Console.WriteLine(ex.Message); }
        Time decreased = first;
        decreased--;
        Console.WriteLine($"После --: {decreased}");
        int totalMinutes = first;
        bool value = (bool)first;
        Console.WriteLine($"Всего минут: {totalMinutes}");
        Console.WriteLine($"Часы и минуты не равны нулю: {value}");
        Console.WriteLine($"Первое меньше второго: {first < second}");
        Console.WriteLine($"Первое больше второго: {first > second}");
        PrintCounts();
    }

    private static void ShowArray()
    {
        Console.WriteLine("1. Пустой массив; 2. Случайный массив; 3. Ввод с клавиатуры");
        int choice = ReadInt("Способ создания: ", 1, 3);
        TimeArray array;
        if (choice == 1)
            array = new TimeArray();
        else
        {
            int length = ReadInt("Размер массива (0–100): ", 0, 100);
            if (choice == 2)
                array = new TimeArray(length, new Random());
            else
            {
                array = new TimeArray(length, true);
            }
        }
        Console.WriteLine(array.GetElements());
        if (array.Length > 0)
            Console.WriteLine($"Максимальное время: {Program.FindMaximum(array)}");
        PrintCounts();
    }

    private static void ShowDemo()
    {
        Console.WriteLine("\nЧасть 1. Класс Time");
        Time first = new Time(2, 10);
        Time second = new Time(1, 30);
        Console.WriteLine($"Первое время: {first}; второе: {second}");
        Console.WriteLine($"Статический метод: {Time.Subtract(first, second)}");
        Console.WriteLine($"Метод объекта: {first.Subtract(second)}");

        Console.WriteLine("\nЧасть 2. Операции");
        Time changed = first;
        changed++;
        Console.WriteLine($"После ++: {changed}");
        changed--;
        Console.WriteLine($"После --: {changed}");
        int minutes = first;
        Console.WriteLine($"Время в минутах: {minutes}");
        Console.WriteLine($"Преобразование в bool: {(bool)first}");
        Console.WriteLine($"Первое больше второго: {first > second}");
        Console.WriteLine($"Первое меньше второго: {first < second}");

        Console.WriteLine("\nЧасть 3. Массив времени");
        TimeArray empty = new TimeArray();
        Console.WriteLine("Пустой массив: " + empty.GetElements());
        TimeArray random = new TimeArray(3, new Random());
        Console.WriteLine("Случайный массив:");
        Console.WriteLine(random.GetElements());
        Console.WriteLine("Введите два элемента массива:");
        TimeArray entered = new TimeArray(2, true);
        Console.WriteLine("Массив, введённый с клавиатуры:");
        Console.WriteLine(entered.GetElements());
        Console.WriteLine("Первый элемент: " + entered[0]);
        try
        {
            Time element = entered[10];
            PrintTime(element);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine("Ошибка индексатора: " + ex.Message);
        }
        Console.WriteLine("Максимальное время: " + Program.FindMaximum(entered));
        PrintCounts();
    }

    private static void PrintCounts()
    {
        Console.WriteLine($"Создано объектов Time: {Time.Count}; TimeArray: {TimeArray.Count}");
    }
}
