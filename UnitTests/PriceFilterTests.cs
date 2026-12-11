namespace UnitTests;

[TestClass]
public sealed class PriceFilterTests
{
    private static List<ActivityModel> Activities()
    {
        return new List<ActivityModel>
        {
            new ActivityModel(1, "Restaurant", "", 50m),
            new ActivityModel(2, "Swimming", "", 15m),
            new ActivityModel(3, "Massage", "", 45m),
            new ActivityModel(4, "Fitness", "", 10m)
        };
    }

    private static List<DishModel> Dishes()
    {
        return new List<DishModel>
        {
            new DishModel(1, "Burger", "", "", 13.95),
            new DishModel(2, "Pizza", "", "", 10.50),
            new DishModel(3, "Steak", "", "", 24.00)
        };
    }

    [DataTestMethod]
    [DataRow(PriceSort.CheapestFirst, new[] { 4, 2, 3, 1 })]
    [DataRow(PriceSort.MostExpensiveFirst, new[] { 1, 3, 2, 4 })]
    [DataRow(PriceSort.Default, new[] { 1, 2, 3, 4 })] // default keeps the original order
    public void ActivitiesAreSortedOnPrice(PriceSort sort, int[] expectedIds)
    {
        List<int> ids = ActivityLogic.SortByPrice(Activities(), sort).Select(a => a.ID).ToList();

        CollectionAssert.AreEqual(expectedIds, ids);
    }

    [DataTestMethod]
    [DataRow(PriceSort.CheapestFirst, new[] { 2, 1, 3 })]
    [DataRow(PriceSort.MostExpensiveFirst, new[] { 3, 1, 2 })]
    [DataRow(PriceSort.Default, new[] { 1, 2, 3 })]
    public void DishesAreSortedOnPrice(PriceSort sort, int[] expectedIds)
    {
        List<int> ids = DishLogic.SortByPrice(Dishes(), sort).Select(d => d.ID).ToList();

        CollectionAssert.AreEqual(expectedIds, ids);
    }

    [TestMethod]
    public void SortingDoesNotChangeTheOriginalList()
    {
        List<DishModel> dishes = Dishes();

        DishLogic.SortByPrice(dishes, PriceSort.MostExpensiveFirst);

        CollectionAssert.AreEqual(new[] { 1, 2, 3 }, dishes.Select(d => d.ID).ToList());
    }

    [TestMethod]
    public void SortOptionCyclesThroughAllChoices()
    {
        Assert.AreEqual(PriceSort.CheapestFirst, PriceSortLogic.Next(PriceSort.Default));
        Assert.AreEqual(PriceSort.MostExpensiveFirst, PriceSortLogic.Next(PriceSort.CheapestFirst));
        Assert.AreEqual(PriceSort.Default, PriceSortLogic.Next(PriceSort.MostExpensiveFirst));
    }
}
