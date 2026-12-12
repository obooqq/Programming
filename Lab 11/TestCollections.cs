using System.Diagnostics;
using Places;

internal class TestCollections
{
    private readonly LinkedList<City> cities = new LinkedList<City>();
    private readonly LinkedList<string> descriptions = new LinkedList<string>();
    private readonly Dictionary<Place, City> byPlace = new Dictionary<Place, City>();
    private readonly Dictionary<string, City> byText = new Dictionary<string, City>();

    public int Count => cities.Count;

    public TestCollections(int count)
    {
        for (int i = 0; i < count; i++)
            Add();
    }

    public void Add()
    {
        int number = Count + 1;
        City city = new City($"Город {number}", 1000, 100000, "Пермский край");
        string text = city.ToString();
        cities.AddLast(city);
        descriptions.AddLast(text);
        byPlace.Add(city.BasePlace, city);
        byText.Add(text, city);
    }

    public void RemoveLast()
    {
        if (cities.Last == null)
        {
            Console.WriteLine("Коллекции пусты.");
            return;
        }

        City city = cities.Last.Value;
        byPlace.Remove(city.BasePlace);
        byText.Remove(city.ToString());
        cities.RemoveLast();
        descriptions.RemoveLast();
    }

    public void Run()
    {
        if (Count == 0)
        {
            Console.WriteLine("Сначала добавьте город.");
            return;
        }

        var middle = cities.First!;
        for (int i = 0; i < Count / 2; i++)
            middle = middle.Next!;

        Console.WriteLine("Среднее время одного поиска в тиках Stopwatch");
        Check("Первый", cities.First!.Value);
        Check("Средний", middle.Value);
        Check("Последний", cities.Last!.Value);
        Check("Отсутствующий", new City("Город 0", 1000, 100000, "Пермский край"));
    }

    private void Check(string position, City original)
    {
        // Создаём равные по содержимому объекты до запуска секундомера.
        City city = new City(original);
        Place key = city.BasePlace;
        string text = city.ToString();
        Console.WriteLine($"\n{position} — {city.Name}");
        Measure("Список городов", () => cities.Contains(city));
        Measure("Список строк", () => descriptions.Contains(text));
        Measure("Ключ Place", () => byPlace.ContainsKey(key));
        Measure("Ключ string", () => byText.ContainsKey(text));
        Measure("Значение City", () => byPlace.ContainsValue(city));
    }

    private static void Measure(string method, Func<bool> search)
    {
        const int repeats = 1000;
        for (int i = 0; i < 100; i++)
            search();

        int found = 0;
        Stopwatch timer = Stopwatch.StartNew();
        for (int i = 0; i < repeats; i++)
        {
            if (search())
                found++;
        }
        timer.Stop();

        double ticks = (double)timer.ElapsedTicks / repeats;
        string result = found == repeats ? "найден" : "не найден";
        Console.WriteLine($"{method,-17} {ticks,10:0.###}  {result}");
    }
}
