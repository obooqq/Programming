using Microsoft.VisualStudio.TestTools.UnitTesting;
using Places;

[assembly: DoNotParallelize]

[TestClass]
public class CollectionTests
{
    private static string RunMenu(string input)
    {
        TextReader oldInput = Console.In;
        TextWriter oldOutput = Console.Out;
        using var output = new StringWriter();
        using var reader = new StringReader(input);
        try
        {
            Console.SetIn(reader);
            Console.SetOut(output);
            Program.Run();
            return output.ToString();
        }
        finally
        {
            Console.SetIn(oldInput);
            Console.SetOut(oldOutput);
        }
    }

    [TestMethod]
    public void StackRemovesNewPlaceFirst()
    {
        string result = RunMenu("1\n2\n1\nПарк\n50\n3\n7\nПарк\n0\n0\n");
        StringAssert.Contains(result, "Парк, Площадь, м²: 50");
        StringAssert.Contains(result, "Место не найдено.");
    }

    [TestMethod]
    public void EmptyStackAllowsAnotherRemoval()
    {
        string result = RunMenu("1\n3\n3\n3\n3\n3\n3\n0\n0\n");
        StringAssert.Contains(result, "Стек пуст.");
    }

    [TestMethod]
    public void DictionaryFindsThenDeletesCity()
    {
        string result = RunMenu("2\n2\n3\nОса\n10\n20\nКрай\n7\n6\n3\n6\n7\n6\n0\n0\n");
        StringAssert.Contains(result, "Оса, Площадь, м²: 10");
        StringAssert.Contains(result, "Номер не найден.");
    }

    [TestMethod]
    public void SortingPreservesKeys()
    {
        string result = RunMenu("2\n6\n0\n0\n");
        int first = result.IndexOf("№ 4. Екатеринбург");
        int second = result.IndexOf("№ 2. Пермский край");
        Assert.IsGreaterThanOrEqualTo(0, first);
        Assert.IsGreaterThan(first, second);
    }

    [TestMethod]
    public void QueriesIncludeMetropolis()
    {
        foreach (string menu in new[] { "1", "2" })
        {
            string result = RunMenu(menu + "\n4\n0\n0\n");
            StringAssert.Contains(result, "Екатеринбург");
            StringAssert.Contains(result, "Городов с учётом мегаполисов: 2");
            StringAssert.Contains(result, "Суммарное население городов: 2500000");
        }
    }

    [TestMethod]
    public void CityCloneHasIndependentRegion()
    {
        City city = new City("Пермь", 10, 20, "Пермский край");
        City copy = (City)city.Clone();
        Assert.AreEqual(city, copy);
        copy.Region.Name = "Другая область";
        Assert.AreEqual("Пермский край", city.Region.Name);
        Assert.AreNotEqual(city, copy);
    }

    [TestMethod]
    public void EqualPlaceFindsCityByKey()
    {
        City city = new City("Оса", 10, 20, "Пермский край");
        var data = new Dictionary<Place, City>();
        data.Add(city.BasePlace, city);
        Assert.IsTrue(data.ContainsKey(new Place("Оса", 10)));
        Assert.IsFalse(data.ContainsKey(new Place("Оса", 11)));
    }

    [TestMethod]
    public void SearchAfterRemovalAndAddition()
    {
        string result = RunMenu("3\n3\n2\n1\n0\n0\n");
        StringAssert.Contains(result, "Последний — Город 1000");
        Assert.AreEqual(15, result.Split("  найден").Length - 1);
        Assert.AreEqual(5, result.Split("  не найден").Length - 1);
    }
}
