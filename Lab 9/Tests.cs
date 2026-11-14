namespace Lab9;

class Tests
{
    private static int total;
    private static int passed;

    private static void Check(string name, bool condition)
    {
        total++;
        if (condition) passed++;
        if (condition)
            Console.WriteLine(name + ": PASS");
        else
            Console.WriteLine(name + ": FAIL");
    }

    public static void Run()
    {
        Time first = new Time(2, 10);
        Time second = new Time(1, 30);
        Time a = Time.Subtract(first, second);
        Time b = first.Subtract(second);
        Check("T01 Статическое вычитание 2:10 - 1:30", a.Hours == 0 && a.Minutes == 40);
        Check("T02 Вычитание методом объекта", b.Hours == 0 && b.Minutes == 40);
        Time c = Time.Subtract(second, first);
        Check("T03 Отрицательная разность заменяется нулём", c.Hours == 0 && c.Minutes == 0);
        Time equal = Time.Subtract(first, first);
        Check("T04 Вычитание равного времени", equal.Hours == 0 && equal.Minutes == 0);
        Time inc = new Time(1, 59); inc++;
        Check("T05 Добавление минуты через час", inc.Hours == 2 && inc.Minutes == 0);
        Time dec = new Time(2, 0); dec--;
        Check("T06 Вычитание минуты через час", dec.Hours == 1 && dec.Minutes == 59);
        Time zero = new Time(); zero--;
        Check("T07 Уменьшение нулевого времени", zero.Hours == 0 && zero.Minutes == 0);
        int minutes = first;
        Check("T08 Неявное преобразование в минуты", minutes == 130);
        Check("T09 bool: оба поля ненулевые", (bool)first);
        Check("T10 bool: нулевые часы", !(bool)new Time(0, 5));
        Check("T11 bool: нулевые минуты", !(bool)new Time(2, 0));
        Check("T12 Сравнение больше и меньше", first > second && second < first);
        Time same = new Time(2, 10);
        Check("T13 Сравнение одинакового времени", !(first < same) && !(first > same));
        try
        {
            Time t = new Time(1, 60);
            Check("T14 Неверные минуты", false);
        }
        catch (ArgumentException)
        {
            Check("T14 Неверные минуты", true);
        }
        try
        {
            Time t = new Time(-1, 0);
            Check("T15 Неверные часы", false);
        }
        catch (ArgumentException)
        {
            Check("T15 Неверные часы", true);
        }
        int before = Time.Count;
        Time counted = new Time(3, 0);
        Check("T16 Счётчик объектов Time", Time.Count == before + 1);
        int beforeArrays = TimeArray.Count;
        TimeArray empty = new TimeArray();
        Check("T17 Пустой массив", empty.Length == 0 && empty.GetElements() == "Массив пуст.");
        try
        {
            Program.FindMaximum(empty);
            Check("T18 Максимум пустого массива", false);
        }
        catch (ArgumentException)
        {
            Check("T18 Максимум пустого массива", true);
        }
        TimeArray array = new TimeArray(new Time[] { new Time(1, 20), new Time(3, 10), new Time(2, 50) });
        Check("T19 Максимум в середине", Program.FindMaximum(array).Hours == 3);
        Check("T20 Получение по индексу", array[0].Minutes == 20);
        try
        {
            Time t = array[-1];
            Check("T21 Индекс ниже границы", false);
        }
        catch (ArgumentException)
        {
            Check("T21 Индекс ниже границы", true);
        }
        try
        {
            Time t = array[3];
            Check("T22 Индекс выше границы", false);
        }
        catch (ArgumentException)
        {
            Check("T22 Индекс выше границы", true);
        }
        array[0] = new Time(4, 0);
        Check("T23 Запись по индексу и новый максимум", Program.FindMaximum(array).Hours == 4);
        TimeArray random = new TimeArray(3, new Random(7));
        Check("T24 Случайное заполнение", random.Length == 3 && random[2].Minutes < 60);
        try
        {
            TimeArray arr = new TimeArray(-1, new Random());
            Check("T25 Отрицательный размер", false);
        }
        catch (ArgumentException)
        {
            Check("T25 Отрицательный размер", true);
        }
        Check("T26 Счётчик объектов TimeArray", TimeArray.Count == beforeArrays + 3);
        try
        {
            Time t = new Time(int.MaxValue / 60, int.MaxValue % 60); t++;
            Check("T27 Нельзя превысить максимальные часы", false);
        }
        catch (ArgumentException)
        {
            Check("T27 Нельзя превысить максимальные часы", true);
        }
        Check("T28 Вывод элементов", array.GetElements().Contains("4 ч. 00 мин."));
        Console.WriteLine($"ИТОГ: {passed}/{total}");
        if (passed != total) Environment.ExitCode = 1;
    }
}
