namespace Places;

public class City : Place
{
    public const int MaximumPopulation = 10_000_000;
    private static readonly string[] Names = { "Пермь", "Екатеринбург", "Тюмень" };
    private static readonly string[] RegionNames = { "Пермский край", "Свердловская область", "Тюменская область" };

    private int population;

    public Region Region { get; private set; }

    public Place BasePlace
    {
        get { return new Place(Name, Area); }
    }

    public override string ToString()
    {
        return $"{Name}, {Area} м², {Population} чел., {Region.Name}";
    }

    public int Population
    {
        get { return population; }
        set { population = Input.RequireRange(value, 1, MaximumPopulation); }
    }

    public City() : this("Без названия", 1, 1, "Пермский край")
    {
    }

    public City(string name, int area, int population, string regionName)
        : base(name, area)
    {
        Population = population;
        Region = new Region { Name = regionName };
    }

    public City(City other) : base(other)
    {
        Population = other.Population;
        Region = new Region(other.Region);
    }

    public override void Show()
    {
        base.Show();
        Console.WriteLine($"  Численность населения: {Population}; область: {Region.Name}");
    }

    public override void Init()
    {
        base.Init();
        Population = Input.ReadNumber("Численность населения: ", 1, MaximumPopulation);
        Region = new Region { Name = Input.ReadText("Область: ") };
    }

    public override void RandomInit()
    {
        var random = Random.Shared;
        var index = random.Next(Names.Length);
        RandomInitPlace(Names[index]);
        Population = random.Next(1, MaximumPopulation + 1);
        Region = new Region { Name = RegionNames[index] };
    }

    public override bool Equals(object? obj)
    {
        return obj is City other && base.Equals(other) && Population == other.Population && Region.Equals(other.Region);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(base.GetHashCode(), Population, Region);
    }

    public override object Clone()
    {
        var copy = (City)ShallowCopy();
        copy.Region = new Region(Region);
        return copy;
    }
}