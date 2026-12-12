using System.Collections;
using Places;

internal class Program
{
    static void Main()
    {
        Console.InputEncoding = System.Text.Encoding.UTF8;
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Run();
    }

    internal static void Run()
    {
        try
        {
            while (true)
            {
                Console.WriteLine("\n1. Стек   2. Словарь   3. Время поиска   0. Выход");
                switch (Input.ReadNumber("Выбор: ", 0, 3))
                {
                    case 1: StackMenu(); break;
                    case 2: DictionaryMenu(); break;
                    case 3: SearchMenu(); break;
                    case 0: return;
                }
            }
        }
        catch (EndOfStreamException)
        {
            Console.WriteLine("Ввод завершён.");
        }
    }

    static Place[] Examples()
    {
        return new Place[]
        {
            new Place("Сквер", 2500),
            new Region("Пермский край", 900000, 20),
            new City("Пермь", 800000, 1000000, "Пермский край"),
            new Metropolis("Екатеринбург", 700000, 1500000, 1, "Свердловская область"),
            new Address("ул. Мира", 120, 15)
        };
    }

    static Place ReadPlace()
    {
        Console.WriteLine("1. Место   2. Область   3. Город   4. Мегаполис   5. Адрес");
        Place place;
        switch (Input.ReadNumber("Тип: ", 1, 5))
        {
            case 1: place = new Place(); break;
            case 2: place = new Region(); break;
            case 3: place = new City(); break;
            case 4: place = new Metropolis(); break;
            default: place = new Address(); break;
        }
        place.Init();
        return place;
    }

    static int ReadAction(string title, int count)
    {
        Console.WriteLine($"\n{title}. Элементов: {count}");
        Console.WriteLine("1. Показать   2. Добавить   3. Удалить   4. Запросы");
        Console.WriteLine("5. Клонировать   6. Сортировать по названию   7. Найти   0. Назад");
        return Input.ReadNumber("Действие: ", 0, 7);
    }

    static void Queries(IEnumerable places)
    {
        int cities = 0;
        long population = 0;
        Console.WriteLine("Мегаполисы:");
        bool found = false;
        foreach (Place place in places)
        {
            if (place is City city)
            {
                cities++;
                population += city.Population;
            }
            if (place is Metropolis)
            {
                place.Show();
                found = true;
            }
        }
        if (!found)
            Console.WriteLine("Мегаполисов нет.");
        Console.WriteLine($"Городов с учётом мегаполисов: {cities}");
        Console.WriteLine($"Суммарное население городов: {population}");
    }

    static void ShowStack(Stack stack)
    {
        if (stack.Count == 0)
            Console.WriteLine("Стек пуст.");
        foreach (Place place in stack)
            place.Show();
    }

    static void StackMenu()
    {
        Stack stack = new Stack(Examples());
        while (true)
        {
            switch (ReadAction("Стек", stack.Count))
            {
                case 0: return;
                case 1: ShowStack(stack); break;
                case 2: stack.Push(ReadPlace()); break;
                case 3:
                    if (stack.Count == 0)
                        Console.WriteLine("Стек пуст.");
                    else
                    {
                        Console.WriteLine("Удалено с вершины:");
                        Place removed = (Place)stack.Pop()!;
                        removed.Show();
                    }
                    break;
                case 4: Queries(stack); break;
                case 5:
                    Stack copy = new Stack();
                    // Добавляем копии со дна, чтобы сохранить порядок стека.
                    Place[] items = new Place[stack.Count];
                    stack.CopyTo(items, 0);
                    for (int i = items.Length - 1; i >= 0; i--)
                        copy.Push(items[i].Clone());
                    Console.WriteLine("Копия стека:");
                    ShowStack(copy);
                    break;
                case 6:
                    Place[] sorted = new Place[stack.Count];
                    stack.CopyTo(sorted, 0);
                    Array.Sort(sorted);
                    stack.Clear();
                    for (int i = sorted.Length - 1; i >= 0; i--)
                        stack.Push(sorted[i]);
                    ShowStack(stack);
                    break;
                case 7:
                    string name = Input.ReadText("Название: ");
                    bool found = false;
                    foreach (Place place in stack)
                    {
                        if (string.Equals(place.Name, name, StringComparison.OrdinalIgnoreCase))
                        {
                            place.Show();
                            found = true;
                        }
                    }
                    if (!found)
                        Console.WriteLine("Место не найдено.");
                    break;
            }
        }
    }

    static void ShowDictionary(ICollection<KeyValuePair<int, Place>> entries)
    {
        if (entries.Count == 0)
            Console.WriteLine("Словарь пуст.");
        foreach (var pair in entries)
        {
            Console.Write($"№ {pair.Key}. ");
            pair.Value.Show();
        }
    }

    static void DictionaryMenu()
    {
        Dictionary<int, Place> places = new Dictionary<int, Place>();
        int nextKey = 1;
        foreach (Place place in Examples())
            places.Add(nextKey++, place);

        while (true)
        {
            switch (ReadAction("Словарь", places.Count))
            {
                case 0: return;
                case 1: ShowDictionary(places); break;
                case 2:
                    places.Add(nextKey, ReadPlace());
                    Console.WriteLine($"Добавлено под номером {nextKey}");
                    nextKey++;
                    break;
                case 3:
                    int key = Input.ReadNumber("Номер для удаления: ", 1, int.MaxValue);
                    Console.WriteLine(places.Remove(key) ? "Удалено." : "Номер не найден.");
                    break;
                case 4: Queries(places.Values); break;
                case 5:
                    Dictionary<int, Place> copy = new Dictionary<int, Place>();
                    foreach (var pair in places)
                        copy.Add(pair.Key, (Place)pair.Value.Clone());
                    Console.WriteLine("Копия словаря:");
                    ShowDictionary(copy);
                    break;
                case 6:
                    var sorted = new List<KeyValuePair<int, Place>>(places);
                    sorted.Sort((a, b) => a.Value.CompareTo(b.Value));
                    ShowDictionary(sorted);
                    break;
                case 7:
                    int number = Input.ReadNumber("Номер для поиска: ", 1, int.MaxValue);
                    if (places.TryGetValue(number, out Place? result))
                        result.Show();
                    else
                        Console.WriteLine("Номер не найден.");
                    break;
            }
        }
    }

    static void SearchMenu()
    {
        TestCollections test = new TestCollections(1000);
        while (true)
        {
            Console.WriteLine($"\nВ каждой коллекции элементов: {test.Count}");
            Console.WriteLine("1. Измерить поиск   2. Добавить город   3. Удалить последний   0. Назад");
            switch (Input.ReadNumber("Выбор: ", 0, 3))
            {
                case 0: return;
                case 1: test.Run(); break;
                case 2: test.Add(); break;
                case 3: test.RemoveLast(); break;
            }
        }
    }
}
