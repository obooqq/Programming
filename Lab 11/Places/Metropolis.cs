namespace Places;

public sealed class Metropolis : City
{
    private static readonly string[] Names = { "Москва", "Санкт-Петербург", "Казань" };
    private static readonly string[] Regions = { "Москва", "Санкт-Петербург", "Республика Татарстан" };
    private int metroLines;

    public int MetroLines
    {
        get { return metroLines; }
        set { metroLines = Input.RequireRange(value, 1, 20); }
    }

    public Metropolis() : this("Без названия", 1, 1, 1, "Пермский край")
    {
    }

    public Metropolis(string name, int area, int population, int metroLines, string regionName)
        : base(name, area, population, regionName)
    {
        MetroLines = metroLines;
    }

    public Metropolis(Metropolis other) : base(other)
    {
        MetroLines = other.MetroLines;
    }

    public override void Show()
    {
        base.Show();
        Console.WriteLine($"  Количество линий метро: {MetroLines}");
    }

    public override void Init()
    {
        base.Init();
        MetroLines = Input.ReadNumber("Количество линий метро: ", 1, 20);
    }

    public override void RandomInit()
    {
        var random = Random.Shared;
        var index = random.Next(Names.Length);
        RandomInitPlace(Names[index]);
        Region.Name = Regions[index];
        Population = random.Next(1_000_000, MaximumPopulation + 1);
        MetroLines = random.Next(1, 21);
    }

    public override bool Equals(object? obj)
    {
        return obj is Metropolis other && base.Equals(other) && MetroLines == other.MetroLines;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(base.GetHashCode(), MetroLines);
    }
}