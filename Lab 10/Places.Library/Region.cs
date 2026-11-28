namespace Places;

public sealed class Region : Place
{
    private static readonly string[] Names = { "Пермский край", "Свердловская область", "Тюменская область" };
    private int districtCount;

    public int DistrictCount
    {
        get { return districtCount; }
        set { districtCount = Input.RequireRange(value, 1, 120); }
    }

    public Region() : this("Без названия", 1, 1)
    {
    }

    public Region(string name, int area, int districtCount)
        : base(name, area)
    {
        DistrictCount = districtCount;
    }

    public Region(Region other) : base(other)
    {
        DistrictCount = other.DistrictCount;
    }

    public override void Show()
    {
        base.Show();
        Console.WriteLine($"  Количество районов: {DistrictCount}");
    }

    public override void Init()
    {
        base.Init();
        DistrictCount = Input.ReadNumber("Количество районов: ", 1, 120);
    }

    public override void RandomInit()
    {
        var random = Random.Shared;
        RandomInitPlace(Names[random.Next(Names.Length)]);
        DistrictCount = random.Next(1, 121);
    }

    public override bool Equals(object? obj)
    {
        return obj is Region other && base.Equals(other) && DistrictCount == other.DistrictCount;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(base.GetHashCode(), DistrictCount);
    }
}