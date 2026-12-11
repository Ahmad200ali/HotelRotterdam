namespace UnitTests;

[TestClass]
public sealed class ActivityBookingTests
{
    private static long GetUserId()
    {
        UserLogic userLogic = new();

        return userLogic.CheckLogin("kevin@kevin.nl", "kevin").Id;
    }

    private static ActivityModel GetAnActivity()
    {
        return new ActivityLogic().GetAll().First();
    }

    private static void RemoveBooking(long userId, int activityId)
    {
        UserActivityLogic logic = new();

        foreach (UserActivityModel booking in logic.GetByUserID(userId).Where(b => b.Activity_Id == activityId))
            logic.DeleteByID(booking.Id);
    }

    [TestMethod]
    public void GuestCanBookAnActivityOnce()
    {
        // arrange
        UserActivityLogic logic = new();
        ActivityModel activity = GetAnActivity();
        long userId = GetUserId();
        bool bookedBefore = logic.IsBooked(userId, activity.ID);
        RemoveBooking(userId, activity.ID);

        // act
        bool first = logic.BookActivity(userId, activity);
        bool second = logic.BookActivity(userId, activity);

        // assert: booked once, the second time is refused
        Assert.IsTrue(first);
        Assert.IsFalse(second);
        Assert.IsTrue(logic.IsBooked(userId, activity.ID));
        Assert.AreEqual(1, logic.GetByUserID(userId).Count(b => b.Activity_Id == activity.ID));

        // put the database back the way it was
        if (!bookedBefore)
            RemoveBooking(userId, activity.ID);
    }

    [DataTestMethod]
    [DataRow(0)]
    [DataRow(-1)]
    public void BookingWithoutUserIsRefused(long userId)
    {
        UserActivityLogic logic = new();

        Assert.IsFalse(logic.BookActivity(userId, GetAnActivity()));
    }

    [TestMethod]
    public void BookingWithoutActivityIsRefused()
    {
        UserActivityLogic logic = new();

        Assert.IsFalse(logic.BookActivity(GetUserId(), null));
        Assert.IsFalse(logic.BookActivity(GetUserId(), new ActivityModel { ID = 0 }));
    }
}
