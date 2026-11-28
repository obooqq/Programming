namespace Places;

public sealed class Address : Place
{
    private static readonly string[] Names = { "ул. Ленина", "ул. Мира", "ул. Пушкина" };
    private int houseNumber;

    public int HouseNumber
    {
        get { return houseNumber; }
        set { houseNumber = Input.RequireRange(value, 1, 400); }
    }

    public Address() : this("Без названия", 1, 1)
    {
    }

    public Address(string name, int area, int houseNumber)
        : base(name, area)
    {
        HouseNumber = houseNumber;
    }

    public Address(Address other) : base(other)
    {
        HouseNumber = other.HouseNumber;
    }

    public override void Show()
    {
        base.Show();
        Console.WriteLine($"  Номер дома: {HouseNumber}");
    }

    public override void Init()
    {
        base.Init();
        HouseNumber = Input.ReadNumber("Номер дома: ", 1, 400);
    }

    public override void RandomInit()
    {
        var random = Random.Shared;
        RandomInitPlace(Names[random.Next(Names.Length)]);
        HouseNumber = random.Next(1, 401);
    }

    public override bool Equals(object? obj)
    {
        return obj is Address other && base.Equals(other) && HouseNumber == other.HouseNumber;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(base.GetHashCode(), HouseNumber);
    }
}