// how a list with prices is sorted, used by the cheap/expensive filters
public enum PriceSort
{
    Default,
    CheapestFirst,
    MostExpensiveFirst
}

public static class PriceSortLogic
{
    // Default -> CheapestFirst -> MostExpensiveFirst -> Default
    public static PriceSort Next(PriceSort sort)
    {
        return sort switch
        {
            PriceSort.Default => PriceSort.CheapestFirst,
            PriceSort.CheapestFirst => PriceSort.MostExpensiveFirst,
            _ => PriceSort.Default
        };
    }

    public static string Label(PriceSort sort)
    {
        return sort switch
        {
            PriceSort.CheapestFirst => "cheapest first",
            PriceSort.MostExpensiveFirst => "most expensive first",
            _ => "default"
        };
    }

    // Default keeps the order of the list
    public static List<T> Sort<T>(List<T> items, Func<T, decimal> price, PriceSort sort)
    {
        return sort switch
        {
            PriceSort.CheapestFirst => items.OrderBy(price).ToList(),
            PriceSort.MostExpensiveFirst => items.OrderByDescending(price).ToList(),
            _ => items.ToList()
        };
    }
}
