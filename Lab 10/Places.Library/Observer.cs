namespace Places;

public sealed class Observer : IInit
{
    private static readonly string[] Names = { "Анна", "Иван", "Мария" };

    public string Name { get; private set; } = "Без имени";

    public void Init()
    {
        Name = Input.ReadText("Имя наблюдателя: ");
    }

    public void RandomInit()
    {
        Name = Names[Random.Shared.Next(Names.Length)];
    }

    public override string ToString()
    {
        return $"Наблюдатель: {Name}";
    }
}