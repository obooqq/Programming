using System.Text;
using Places;

internal static class Program
{
    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        try
        {
            RunDemo();
        }
        catch (EndOfStreamException)
        {
            Console.WriteLine("\nВвод завершён.");
        }
    }

    private static void RunDemo()
    {
        var metropolis = new Metropolis();
        Place[] places =
        {
            new Place(), new Region(), new City(), metropolis, new Address(),
            new City(), new Metropolis()
        };

        ShowPlaces(places);
        RunQueries(places);

        Console.WriteLine("\n3. Интерфейсы, сортировка и копирование");
        SortAndSearch(places);
        ShowInitialization();
        ShowCopying(metropolis);
    }

    private static void ShowPlaces(Place[] places)
    {
        Console.WriteLine("1. Наследование");
        foreach (var place in places)
            place.RandomInit();

        Console.WriteLine("\nНевиртуальный вывод:");
        PrintPlaces(places);

        Console.WriteLine("\nВиртуальный вывод:");
        foreach (var place in places)
            place.Show();
    }

    private static void RunQueries(Place[] places)
    {
        Console.WriteLine("\n2. Запросы");
        var regionName = Input.ReadText("Область (например, Пермский край): ");
        var cityNames = Queries.GetCityNames(places, regionName);
        var population = Queries.SumPopulation(places, regionName);
        Console.WriteLine($"Города: {FormatNames(cityNames)}");
        Console.WriteLine($"Суммарное население: {population}");

        var minPopulation = Input.ReadNumber("Минимальное население мегаполиса: ", 1, City.MaximumPopulation);
        var metropolisNames = Queries.GetMetropolisNames(places, minPopulation);
        Console.WriteLine($"Мегаполисы: {FormatNames(metropolisNames)}");
    }

    private static void SortAndSearch(Place[] places)
    {
        Array.Sort(places);
        Console.WriteLine("Сортировка по названию (IComparable):");
        PrintPlaces(places);

        var areaComparer = new AreaComparer();
        Array.Sort(places, areaComparer);
        Console.WriteLine("\nСортировка по площади (IComparer):");
        PrintPlaces(places);

        var area = Input.ReadNumber("Искомая площадь: ", 1, Place.MaximumArea);
        var key = new Place("Ключ поиска", area);
        var index = Search.FindIndex(places, key, areaComparer);
        if (index < 0)
            Console.WriteLine("Ручной бинарный поиск: не найдено");
        else
            Console.WriteLine($"Ручной бинарный поиск: {places[index].Name}");
    }

    private static void ShowInitialization()
    {
        IInit[] objects = { new Place(), new Region(), new City(), new Metropolis(), new Address(), new Observer() };
        Console.WriteLine("\nМассив IInit после RandomInit():");
        foreach (var obj in objects)
        {
            obj.RandomInit();
            PrintObject(obj);
        }

        var number = Input.ReadNumber($"Номер элемента для Init() (1–{objects.Length}, 0 — пропуск): ",
            0, objects.Length);
        if (number > 0)
        {
            var obj = objects[number - 1];
            obj.Init();
            PrintObject(obj);
        }
    }

    private static void ShowCopying(Metropolis metropolis)
    {
        var shallowCopy = (Metropolis)metropolis.ShallowCopy();
        var clone = (Metropolis)metropolis.Clone();
        Console.WriteLine($"До изменения равны по значениям: {metropolis.Equals(shallowCopy)} и {metropolis.Equals(clone)}");

        shallowCopy.Region.Name = "Другая область";

        Console.WriteLine("\nПосле изменения области у поверхностной копии:");
        Console.WriteLine($"Оригинал: {metropolis.Region.Name}");
        Console.WriteLine($"Поверхностная копия: {shallowCopy.Region.Name}");
        Console.WriteLine($"Глубокий клон: {clone.Region.Name}");
    }

    private static string FormatNames(List<string> names)
    {
        if (names.Count == 0)
            return "нет совпадений";

        return string.Join(", ", names);
    }

    private static void PrintPlaces(Place[] places)
    {
        foreach (var place in places)
            place.ShowBase();
    }

    private static void PrintObject(IInit obj)
    {
        var place = obj as Place;
        if (place != null)
            place.Show();
        else
            Console.WriteLine(obj);
    }
}