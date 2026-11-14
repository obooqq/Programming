namespace Lab9;

class Program
{
    static void Main(string[] args)
    {
        if (args.Length > 0 && args[0] == "--test")
            Tests.Run();
        else
            TimeUI.Run();
    }

    public static Time FindMaximum(TimeArray array)
    {
        if (array.Length == 0)
            throw new ArgumentException("Массив пуст.");
        Time maximum = array[0];
        for (int i = 1; i < array.Length; i++)
        {
            if (array[i] > maximum)
                maximum = array[i];
        }
        return maximum;
    }
}
