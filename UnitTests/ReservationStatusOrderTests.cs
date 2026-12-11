namespace UnitTests;

[TestClass]
public sealed class ReservationStatusOrderTests
{
    private static HotelReservationModel Reservation(int id, string status)
    {
        return new HotelReservationModel { Id = id, Status = status };
    }

    [TestMethod]
    public void ReservationsAreGroupedCheckedInReservedCheckedOut()
    {
        // arrange: mixed up, like the list from the database (sorted on start date)
        List<HotelReservationModel> reservations = new()
        {
            Reservation(1, HotelReservationLogic.StatusCheckedOut),
            Reservation(2, HotelReservationLogic.StatusReserved),
            Reservation(3, HotelReservationLogic.StatusCheckedIn),
            Reservation(4, HotelReservationLogic.StatusReserved),
            Reservation(5, "Pending"),
            Reservation(6, HotelReservationLogic.StatusCheckedIn),
            Reservation(7, "Cancelled"),
            Reservation(8, "Pending")
        };

        // act
        List<int> order = HotelReservationLogic.SortByStatus(reservations)
            .Select(r => (int)r.Id).ToList();

        // assert: groups in the right order, other statuses grouped together at the end,
        // inside a group the date order stays
        CollectionAssert.AreEqual(new List<int> { 3, 6, 2, 4, 1, 7, 5, 8 }, order);
    }

    [TestMethod]
    public void EmptyListStaysEmpty()
    {
        Assert.AreEqual(0, HotelReservationLogic.SortByStatus(new List<HotelReservationModel>()).Count);
    }
}
