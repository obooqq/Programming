namespace Lab9;

class TimeArray
{
    private Time[] times;
    private static int count = 0;

    public int Length
    {
        get { return times.Length; }
    }

    public static int Count
    {
        get { return count; }
    }

    public TimeArray()
    {
        times = new Time[0];
        count++;
    }

    public TimeArray(int length, Random random)
    {
        if (length < 0 || random == null)
            throw new ArgumentException("Неверные параметры массива.");
        times = new Time[length];
        for (int i = 0; i < length; i++)
            times[i] = new Time(random.Next(0, 24), random.Next(0, 60));
        count++;
    }

    public TimeArray(int length, bool fromKeyboard)
    {
        if (length < 0 || !fromKeyboard)
            throw new ArgumentException("Неверные параметры массива.");
        times = new Time[length];
        for (int i = 0; i < length; i++)
            times[i] = TimeUI.ReadArrayElement(i);
        count++;
    }

    public TimeArray(Time[] values)
    {
        if (values == null)
            throw new ArgumentException("Массив не задан.");
        times = new Time[values.Length];
        for (int i = 0; i < values.Length; i++)
        {
            if (values[i] == null)
                throw new ArgumentException("Элемент не задан.");
            times[i] = values[i];
        }
        count++;
    }

    public Time this[int index]
    {
        get
        {
            if (index < 0 || index >= times.Length)
                throw new ArgumentException("Индекс вне границ массива.");
            return times[index];
        }
        set
        {
            if (index < 0 || index >= times.Length)
                throw new ArgumentException("Индекс вне границ массива.");
            if (value == null)
                throw new ArgumentException("Элемент не задан.");
            times[index] = value;
        }
    }

    public string GetElements()
    {
        if (Length == 0)
            return "Массив пуст.";
        string result = "";
        for (int i = 0; i < Length; i++)
            result += $"{i + 1}: {times[i]}\n";
        return result;
    }
}
