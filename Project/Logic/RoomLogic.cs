
public class RoomLogic
{
    private readonly RoomAccess _access = new();
    private readonly HotelReservationAccess _reservationAccess = new();

    public bool WriteRoom(RoomModel room)
    {
        if (room == null)
            return false;

        // a room always needs a name
        if (string.IsNullOrWhiteSpace(room.Name))
            return false;

        _access.Write(room);
        return true;
    }

    public bool WriteRoom(string name, string type,
                          string description, decimal price, int floor, string location)
    {
        RoomModel room = new()
        {
            Name = name,
            Type = type,
            Description = description,
            Price = price,
            Floor = floor,
            Location = location
        };

        return WriteRoom(room);
    }

    // Keep the existing call pattern available for other features and tests.
    public bool WriteRoom(string name, string type, string description, decimal price)
    {
        return WriteRoom(name, type, description, price, 0, "");
    }

    public RoomModel SearchRoomByID(int id)
    {
        if (id <= 0)
            return null;

        return _access.GetRoomByID(id);
    }

    public bool UpdateRoom(RoomModel room)
    {
        if (room == null || room.ID <= 0)
            return false;

        if (string.IsNullOrWhiteSpace(room.Name))
            return false;

        _access.UpdateRoom(room);
        return true;
    }

    public bool UpdateRoom(RoomModel room, DateTime effectiveDate, out DateTime? minimumEffectiveDate)
    {
        minimumEffectiveDate = null;
        if (room == null || room.ID <= 0 || string.IsNullOrWhiteSpace(room.Name))
            return false;

        minimumEffectiveDate = GetMinimumRoomChangeDate(room.ID);
        if (minimumEffectiveDate.HasValue && effectiveDate.Date < minimumEffectiveDate.Value.Date)
            return false;

        _access.UpdateRoom(room);
        return true;
    }

    public DateTime? GetMinimumRoomChangeDate(int roomId)
    {
        if (roomId <= 0)
            return null;

        return _reservationAccess.GetAllReservations()
            .Where(reservation => reservation.Room_Id == roomId)
            .Select(reservation => (DateTime?)reservation.EndDate)
            .Max();
    }

    public bool UpdateRoom(int id, string name, string type,
                           string description, decimal price)
    {
        RoomModel room = new()
        {
            ID = id,
            Name = name,
            Type = type,
            Description = description,
            Price = price
        };

        return UpdateRoom(room);
    }

    public bool DeleteRoom(RoomModel room)
    {
        if (room == null || room.ID <= 0)
            return false;

        return DeleteRoomByID(room.ID);
    }

    public bool DeleteRoomByID(int id)
    {
        if (id <= 0)
            return false;

        // a room that still has reservations can not be deleted
        if (HasReservations(id))
            return false;

        return _access.DeleteByID(id);
    }

    public bool HasReservations(int id)
    {
        if (id <= 0)
            return false;

        return _reservationAccess.RoomHasReservations(id);
    }

    public List<RoomModel> GetAllRooms()
    {
        return _access.GetAllRooms();
    }

    // only rooms with a name and a price can be booked by a guest,
    // an unfinished room stays visible for the admin so it can be fixed
    public List<RoomModel> GetBookableRooms()
    {
        return GetAllRooms().Where(IsBookable).ToList();
    }

    public static bool IsBookable(RoomModel room)
    {
        return room != null && !string.IsNullOrWhiteSpace(room.Name) && room.Price > 0;
    }
}
