using Places;
using Microsoft.VisualStudio.TestTools.UnitTesting;

[assembly: DoNotParallelize]

namespace Places.Tests;

[TestClass]
public sealed class ModelTests
{
    [TestMethod]
    public void PropertiesRejectInvalidValues()
    {
        var item = new Place("  Имя  ", 1);
        Assert.AreEqual("Имя", item.Name);
        Assert.ThrowsExactly<ArgumentException>(() => item.Name = " ");
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => item.Area = 0);
        item.Area = Place.MaximumArea;
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => item.Area++);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Region().DistrictCount = 0);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Region().DistrictCount = 121);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new City().Population = 0);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new City().Population = 10_000_001);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Metropolis().MetroLines = 0);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Metropolis().MetroLines = 21);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Address().HouseNumber = 0);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Address().HouseNumber = 401);
    }

    [TestMethod]
    public void CopyConstructorsCopyValuesAndProduceEqualHashes()
    {
        var item = new Metropolis();
        var copy = new Metropolis(item);
        Assert.AreEqual(item, copy);
        Assert.AreEqual(item.GetHashCode(), copy.GetHashCode());
        Assert.AreNotSame(item.Region, copy.Region);
        Assert.IsFalse(item.Equals(null));
        Assert.IsFalse(item.Equals("Название"));
        var place = new Place("Парк", 20);
        var region = new Region("Край", 80, 4);
        var city = new City("Город", 10, 100, "Край");
        var address = new Address("ул. Ленина", 1, 5);
        Assert.AreEqual(place, new Place(place));
        Assert.AreEqual(region, new Region(region));
        Assert.AreEqual(city, new City(city));
        Assert.AreEqual(address, new Address(address));
    }

    [TestMethod]
    public void ShallowCopySharesNestedObjectAndClonePreservesType()
    {
        var original = new Metropolis();
        var shallow = (Metropolis)original.ShallowCopy();
        ICloneable source = original;
        var clone = (Metropolis)source.Clone();
        Assert.AreNotSame(original, shallow);
        Assert.AreEqual(typeof(Metropolis), clone.GetType());
        Assert.AreEqual(original, clone);
        Assert.AreSame(original.Region, shallow.Region);
        Assert.AreNotSame(original.Region, clone.Region);
        shallow.Region.Name = "Другая область";
        Assert.AreEqual("Другая область", original.Region.Name);
        Assert.AreEqual("Пермский край", clone.Region.Name);
        Assert.AreEqual(original, shallow);
        Assert.AreNotEqual(original, clone);
    }

    [TestMethod]
    public void SortingAndSearchWorkAtBothEndsAndHandleMissingValues()
    {
        Place[] items = { new Place("z", 3), new Place("C", 1), new Place("a", 5) };
        Array.Sort(items);
        CollectionAssert.AreEqual(new[] { "a", "C", "z" }, new[] { items[0].Name, items[1].Name, items[2].Name });

        var comparer = new AreaComparer();
        Array.Sort(items, comparer);
        CollectionAssert.AreEqual(new[] { 1, 3, 5 }, new[] { items[0].Area, items[1].Area, items[2].Area });
        Assert.AreEqual(0, Search.FindIndex(items, new Place("Ключ", 1), comparer));
        Assert.AreEqual(2, Search.FindIndex(items, new Place("Ключ", 5), comparer));
        Assert.AreEqual(-1, Search.FindIndex(items, new Place("Ключ", 4), comparer));
        Assert.AreEqual(-1, Search.FindIndex(Array.Empty<Place>(), items[0], comparer));
    }

    [TestMethod]
    public void VirtualShowPrintsDerivedDetailsAndRandomInitFillsEachType()
    {
        Place metropolis = new Metropolis();
        var observer = new Observer();
        IInit[] objects = { new Place(), new Region(), new City(), metropolis, new Address(), observer };
        foreach (var obj in objects)
        {
            obj.RandomInit();
            if (obj is Place place)
            {
                Assert.AreNotEqual("Без названия", place.Name);
                Assert.IsGreaterThan(0, place.Area);
            }
        }

        Assert.AreNotEqual("Без имени", observer.Name);

        var previous = Console.Out;
        using var output = new StringWriter();
        try
        {
            Console.SetOut(output);
            metropolis.ShowBase();
            Assert.DoesNotContain("Количество линий метро", output.ToString());
            metropolis.Show();
            StringAssert.Contains(output.ToString(), "Количество линий метро");
        }
        finally
        {
            Console.SetOut(previous);
        }
    }

    [TestMethod]
    public void InitReadsInheritedFieldsAndRetriesInvalidInput()
    {
        var previousInput = Console.In;
        var previousOutput = Console.Out;
        using var input = new StringReader("\nМесто\nчисло\n24\n500000\nКрай\n10\nРита\n");
        using var output = new StringWriter();
        try
        {
            Console.SetIn(input);
            Console.SetOut(output);
            var model = new Metropolis();
            IInit item = model;
            item.Init();
            Assert.AreEqual(24, model.Area);
            Assert.AreEqual(10, model.MetroLines);
            Assert.AreEqual("Край", model.Region.Name);
            var observer = new Observer();
            observer.Init();
            Assert.AreEqual("Рита", observer.Name);
            Assert.ThrowsExactly<EndOfStreamException>(() => observer.Init());
        }
        finally
        {
            Console.SetIn(previousInput);
            Console.SetOut(previousOutput);
        }
    }

    [TestMethod]
    public void CityQueriesIncludeMetropolisesAndIgnoreOtherRegions()
    {
        Place[] items = {
            new City("Город", 1, 100, "Край"),
            new Metropolis("Мегаполис", 1, 500, 2, "Край"),
            new City("Другой город", 1, 900, "Другая область"),
            new Region("Край", 1, 5)
        };

        CollectionAssert.AreEqual(new[] { "Город", "Мегаполис" }, Queries.GetCityNames(items, "край"));
        Assert.AreEqual(600L, Queries.SumPopulation(items, "Край"));
        CollectionAssert.AreEqual(new[] { "Мегаполис" }, Queries.GetMetropolisNames(items, 500));
        Assert.IsEmpty(Queries.GetMetropolisNames(items, 501));
        Assert.AreEqual(0L, Queries.SumPopulation(items, "Нет области"));
    }

    [TestMethod]
    public void EqualityIncludesDerivedFieldsAndRegion()
    {
        var place = new Metropolis("Город", 10, 500, 1, "Край");
        Assert.AreNotEqual(place, new Metropolis("Город", 10, 500, 2, "Край"));
        Assert.IsFalse(place.Equals(new City("Город", 10, 500, "Край")));
        Assert.AreNotEqual(place, new Metropolis("Город", 10, 500, 1, "Другая область"));
        var copy = new Metropolis(place);
        copy.Region.DistrictCount = 30;
        Assert.AreNotEqual(place, copy);
    }
}