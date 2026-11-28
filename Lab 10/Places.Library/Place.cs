namespace Places;

public class Place : IInit, IComparable<Place>, ICloneable
{
    public const int MaximumArea = 10_000_000;
    private static readonly string[] Names = { "Парк", "Сквер", "Площадь" };

    private string name = "Без названия";
    private int area;

    public string Name
    {
        get { return name; }
        set { name = Input.RequireText(value); }
    }

    public int Area
    {
        get { return area; }
        set { area = Input.RequireRange(value, 1, MaximumArea); }
    }

    public Place() : this("Без названия", 1)
    {
    }

    public Place(string name, int area)
    {
        Name = name;
        Area = area;
    }

    public Place(Place other) : this(other.Name, other.Area)
    {
    }

    public void ShowBase()
    {
        Console.WriteLine($"{Name}, Площадь, м²: {Area}");
    }

    public virtual void Show()
    {
        ShowBase();
    }

    public virtual void Init()
    {
        Name = Input.ReadText("Название: ");
        Area = Input.ReadNumber("Площадь, м²: ", 1, MaximumArea);
    }

    public virtual void RandomInit()
    {
        RandomInitPlace(Names[Random.Shared.Next(Names.Length)]);
    }

    public override bool Equals(object? obj)
    {
        return obj is Place other
            && GetType() == other.GetType()
            && Name == other.Name
            && Area == other.Area;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(GetType(), Name, Area);
    }

    public int CompareTo(Place? other)
    {
        if (other == null)
            return 1;

        return string.Compare(Name, other.Name, StringComparison.OrdinalIgnoreCase);
    }

    public Place ShallowCopy()
    {
        return (Place)MemberwiseClone();
    }

    public virtual object Clone()
    {
        return ShallowCopy();
    }

    protected void RandomInitPlace(string placeName)
    {
        var random = Random.Shared;
        Name = placeName;
        Area = random.Next(1, 10_001);
    }
}