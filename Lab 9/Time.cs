namespace Lab9;

class Time
{
    private int hours;
    private int minutes;
    private static int count = 0;

    public int Hours
    {
        get { return hours; }
        set
        {
            if (value >= 0 && value <= (int.MaxValue - minutes) / 60)
                hours = value;
            else
                throw new ArgumentException("Часы выходят за допустимый диапазон.");
        }
    }

    public int Minutes
    {
        get { return minutes; }
        set
        {
            if (value >= 0 && value < 60 && hours <= (int.MaxValue - value) / 60)
                minutes = value;
            else
                throw new ArgumentException("Минуты должны быть от 0 до 59, общее количество минут не должно превышать int.MaxValue.");
        }
    }

    public static int Count
    {
        get { return count; }
    }

    public Time()
    {
        Hours = 0;
        Minutes = 0;
        count++;
    }

    public Time(int hours, int minutes)
    {
        Hours = hours;
        Minutes = minutes;
        count++;
    }

    public static Time Subtract(Time first, Time second)
    {
        int firstMinutes = first.Hours * 60 + first.Minutes;
        int secondMinutes = second.Hours * 60 + second.Minutes;
        int result = firstMinutes - secondMinutes;
        if (result < 0)
            result = 0;
        return new Time(result / 60, result % 60);
    }

    public Time Subtract(Time other)
    {
        int firstMinutes = Hours * 60 + Minutes;
        int secondMinutes = other.Hours * 60 + other.Minutes;
        int result = firstMinutes - secondMinutes;
        if (result < 0)
            result = 0;
        return new Time(result / 60, result % 60);
    }

    public static Time operator ++(Time time)
    {
        int totalMinutes = time.Hours * 60 + time.Minutes;
        if (totalMinutes == int.MaxValue)
            throw new ArgumentException("Нельзя увеличить максимальное время.");
        totalMinutes++;
        return new Time(totalMinutes / 60, totalMinutes % 60);
    }

    public static Time operator --(Time time)
    {
        int totalMinutes = time.Hours * 60 + time.Minutes;
        if (totalMinutes > 0)
            totalMinutes--;
        return new Time(totalMinutes / 60, totalMinutes % 60);
    }

    public static implicit operator int(Time time)
    {
        return time.Hours * 60 + time.Minutes;
    }

    public static explicit operator bool(Time time)
    {
        return time.Hours != 0 && time.Minutes != 0;
    }

    public static bool operator <(Time first, Time second)
    {
        int firstMinutes = first;
        int secondMinutes = second;
        return firstMinutes < secondMinutes;
    }

    public static bool operator >(Time first, Time second)
    {
        int firstMinutes = first;
        int secondMinutes = second;
        return firstMinutes > secondMinutes;
    }

    public override string ToString()
    {
        return $"{Hours} ч. {Minutes:D2} мин.";
    }
}
