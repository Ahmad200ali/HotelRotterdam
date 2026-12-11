namespace UnitTests;

[TestClass]
public sealed class BookableRoomTests
{
    [TestMethod]
    public void FinishedRoomIsBookable()
    {
        Assert.IsTrue(RoomLogic.IsBookable(new RoomModel(1, "Room 101", "Single", "test", 75m)));
    }

    [DataTestMethod]
    [DataRow(null, 75)]   // no name
    [DataRow("", 75)]
    [DataRow("   ", 75)]
    [DataRow("Room 101", 0)]  // no price, would be booked for free
    [DataRow("Room 101", -10)]
    public void UnfinishedRoomIsNotBookable(string name, int price)
    {
        Assert.IsFalse(RoomLogic.IsBookable(new RoomModel(1, name, "Single", "test", price)));
    }

    [TestMethod]
    public void NoRoomIsNotBookable()
    {
        Assert.IsFalse(RoomLogic.IsBookable(null));
    }
}
