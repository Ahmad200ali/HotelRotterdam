using System.Collections.Generic;

public class UserActivityLogic
{
    private UserActivityAccess _userActivityAccess =
        new UserActivityAccess();

    public void Add(UserActivityModel userActivity)
    {
        _userActivityAccess.Write(userActivity);
    }

    // a guest can book an existing activity once
    public bool BookActivity(long userId, ActivityModel activity)
    {
        if (userId <= 0 || activity == null || activity.ID <= 0)
            return false;

        if (IsBooked(userId, activity.ID))
            return false;

        _userActivityAccess.Write(new UserActivityModel(0, userId, activity.ID));
        return true;
    }

    public bool IsBooked(long userId, int activityId)
    {
        return GetByUserID(userId).Exists(b => b.Activity_Id == activityId);
    }

    public List<UserActivityModel> GetAll()
    {
        return _userActivityAccess.GetAll();
    }

    public List<UserActivityModel> GetByUserID(long userId)
    {
        return _userActivityAccess.GetByUserID(userId);
    }

    public List<UserActivityModel> GetByActivityID(int activityId)
    {
        return _userActivityAccess.GetByActivityID(activityId);
    }

    public bool DeleteByID(int id)
    {
        return _userActivityAccess.DeleteByID(id);
    }
}