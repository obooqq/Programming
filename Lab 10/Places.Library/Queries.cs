namespace Places;

public static class Queries
{
    public static List<string> GetCityNames(Place[] places, string regionName)
    {
        var names = new List<string>();
        foreach (var place in places)
        {
            if (place is City city && MatchesRegion(city, regionName))
                names.Add(city.Name);
        }

        return names;
    }

    public static long SumPopulation(Place[] places, string regionName)
    {
        long population = 0;
        foreach (var place in places)
        {
            var city = place as City;
            if (city != null && MatchesRegion(city, regionName))
                population += city.Population;
        }

        return population;
    }

    public static List<string> GetMetropolisNames(Place[] places, int minimumPopulation)
    {
        var names = new List<string>();
        foreach (var place in places)
        {
            if (place is Metropolis metropolis && metropolis.Population >= minimumPopulation)
                names.Add(metropolis.Name);
        }

        return names;
    }

    private static bool MatchesRegion(City city, string regionName)
    {
        return string.Equals(city.Region.Name, regionName, StringComparison.OrdinalIgnoreCase);
    }
}