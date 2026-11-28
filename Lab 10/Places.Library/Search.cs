namespace Places;

public static class Search
{
    public static int FindIndex(Place[] places, Place target, IComparer<Place> comparer)
    {
        var left = 0;
        var right = places.Length - 1;

        while (left <= right)
        {
            var middle = left + (right - left) / 2;
            var comparison = comparer.Compare(places[middle], target);
            if (comparison == 0)
                return middle;
            if (comparison < 0)
                left = middle + 1;
            else
                right = middle - 1;
        }

        return -1;
    }
}