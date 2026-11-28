namespace Places;

public sealed class AreaComparer : IComparer<Place>
{
    public int Compare(Place? first, Place? second)
    {
        if (first == second)
            return 0;
        if (first == null)
            return -1;
        if (second == null)
            return 1;

        return first.Area.CompareTo(second.Area);
    }
}