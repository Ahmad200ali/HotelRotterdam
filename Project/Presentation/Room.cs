
static class Room
{
    private static readonly RoomLogic roomLogic = new RoomLogic();
    private static readonly RoomTypeLogic roomTypeLogic = new RoomTypeLogic();
    private static readonly string[] MapPositionCodes =
    {
        "A1", "B1", "B2", "B3", "C1", "C2", "C3", "C4", "C5",
        "D1", "D2", "D3", "D4", "D5", "D6", "D7", "D8", "D9", "D10"
    };

    public static void Start()
    {
        bool running = true;

        List<string> options = new List<string>
        {
            "1. View all rooms",
            "2. Add a room",
            "3. Manage room types",
            "4. Exit"
        };

        while (running)
        {
            int choice = ArrowMenu.Show("     ROOM MANAGEMENT DASHBOARD", options);

            switch (choice)
            {
                case 0:
                    ViewAllRooms();
                    break;

                case 1:
                    AddRoom();
                    break;

                case 2:
                    ManageRoomTypes();
                    break;

                case 3:
                case -1:
                    running = false;
                    break;
            }
        }
    }

    private static void ViewAllRooms()
    {
        string sortBy = "type";
        int selectedRoom = 0;

        while (true)
        {
            List<RoomModel> rooms = SortRooms(roomLogic.GetAllRooms(), sortBy);
            if (selectedRoom >= rooms.Count)
                selectedRoom = Math.Max(0, rooms.Count - 1);

            if (rooms.Count == 0)
            {
                Console.Clear();
                Console.WriteLine("No rooms found.");
                WaitForKey();
                return;
            }

            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("ALL ROOMS");
            Console.ResetColor();
            Console.WriteLine($"Sorted by: {sortBy}  |  [N] New room  [1] Name  [2] Type  [3] Price  [Esc] Back\n");
            Console.WriteLine($"{ "#",-5} { "Room",-24} { "Type",-20} { "Price",12}");
            Console.WriteLine(new string('-', 65));

            for (int i = 0; i < rooms.Count; i++)
            {
                RoomModel room = rooms[i];
                string row = $"{i + 1,-5} {Truncate(room.Name, 24),-24} {Truncate(room.Type, 20),-20} {room.Price,12:C}";
                if (i == selectedRoom)
                {
                    Console.BackgroundColor = ConsoleColor.DarkGray;
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.WriteLine($"> {row}");
                    Console.ResetColor();
                }
                else
                    Console.WriteLine($"  {row}");
            }
            Console.WriteLine("\nUse ↑/↓ to select a room and Enter to open it.");

            ConsoleKeyInfo key = Console.ReadKey(true);
            if (key.Key == ConsoleKey.UpArrow)
            {
                selectedRoom = (selectedRoom - 1 + rooms.Count) % rooms.Count;
                continue;
            }
            if (key.Key == ConsoleKey.DownArrow)
            {
                selectedRoom = (selectedRoom + 1) % rooms.Count;
                continue;
            }
            if (key.Key == ConsoleKey.Enter)
            {
                RoomOptions(rooms[selectedRoom]);
                continue;
            }
            if (key.Key == ConsoleKey.Escape)
                return;
            if (key.Key == ConsoleKey.N)
            {
                AddRoom();
                continue;
            }
            if (key.Key == ConsoleKey.D1 || key.Key == ConsoleKey.NumPad1)
            {
                sortBy = "name";
                selectedRoom = 0;
                continue;
            }
            if (key.Key == ConsoleKey.D2 || key.Key == ConsoleKey.NumPad2)
            {
                sortBy = "type";
                selectedRoom = 0;
                continue;
            }
            if (key.Key == ConsoleKey.D3 || key.Key == ConsoleKey.NumPad3)
            {
                sortBy = "price";
                selectedRoom = 0;
                continue;
            }
        }
    }

    private static List<RoomModel> SortRooms(List<RoomModel> rooms, string sortBy)
    {
        return sortBy switch
        {
            "name" => rooms.OrderBy(room => room.Name, StringComparer.OrdinalIgnoreCase).ToList(),
            "price" => rooms.OrderBy(room => room.Price).ThenBy(room => room.Name, StringComparer.OrdinalIgnoreCase).ToList(),
            _ => rooms.OrderBy(room => room.Type, StringComparer.OrdinalIgnoreCase)
                      .ThenBy(room => room.Name, StringComparer.OrdinalIgnoreCase).ToList()
        };
    }

    private static string Truncate(string value, int width)
    {
        value ??= "";
        return value.Length <= width ? value : value.Substring(0, width - 1) + "…";
    }

    private static void RoomOptions(RoomModel room)
    {
        string title = $"ID: {room.ID}\n" +
                       $"Name: {room.Name}\n" +
                       $"Type: {room.Type}\n" +
                       $"Floor: {room.Floor}\n" +
                       $"Location: {room.Location}\n" +
                       $"Description: {room.Description}\n" +
                       $"Price: {room.Price:C}";

        int choice = ArrowMenu.Show(title, new List<string> { "Update room", "Delete room", "Back" });

        if (choice == 0)
            UpdateRoom(room);
        else if (choice == 1)
            DeleteRoom(room);
    }

    private static void AddRoom()
    {
        string type = ChooseRoomType(null);
        if (type == null)
            return;

        Console.Clear();
        Console.WriteLine($"Room type: {type}\n");

        Console.WriteLine("Enter room name:");
        string name = Console.ReadLine() ?? "";
        if (string.IsNullOrWhiteSpace(name))
        {
            ShowMessage("Room name can not be empty!", false);
            WaitForKey();
            return;
        }

        Console.WriteLine("Enter room description:");
        string description = Console.ReadLine() ?? "";

        Console.WriteLine("Enter floor number:");
        if (!int.TryParse(Console.ReadLine(), out int floor) || floor < 0)
        {
            ShowMessage("Invalid floor number!", false);
            WaitForKey();
            return;
        }

        string location = ChooseMapPosition(floor, null, null);
        if (location == null)
            return;

        Console.WriteLine("Enter room price:");
        if (!Check.TryParsePrice(Console.ReadLine() ?? "", out decimal price)
            || price < 0)
        {
            ShowMessage("Invalid price!", false);
            WaitForKey();
            return;
        }

        bool result = roomLogic.WriteRoom(
            name, type, description, price, floor, location.Trim());

        ShowMessage(
            result ? "Room added successfully!" : "Failed to add room!",
            result);
        WaitForKey();
    }

    private static void UpdateRoom(RoomModel room)
    {
        string type = ChooseRoomType(room.Type);
        if (type == null)
            return;

        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("Press Enter without typing anything to keep the current value.\n");
        Console.ResetColor();

        Console.WriteLine($"Room type: {type}\n");

        Console.WriteLine($"Name [{room.Name}]:");
        string name = Console.ReadLine() ?? "";
        if (!string.IsNullOrWhiteSpace(name))
            room.Name = name;

        // old rooms can still have no name, then Enter is not allowed
        if (string.IsNullOrWhiteSpace(room.Name))
        {
            ShowMessage("Room name can not be empty!", false);
            WaitForKey();
            return;
        }

        Console.WriteLine($"Description [{room.Description}]:");
        string description = Console.ReadLine() ?? "";
        if (!string.IsNullOrWhiteSpace(description))
            room.Description = description;

        Console.WriteLine($"Floor [{room.Floor}]:");
        string floorInput = Console.ReadLine() ?? "";
        if (!string.IsNullOrWhiteSpace(floorInput))
        {
            if (!int.TryParse(floorInput, out int floor) || floor < 0)
            {
                ShowMessage("Invalid floor number!", false);
                WaitForKey();
                return;
            }
            room.Floor = floor;
        }

        string location = ChooseMapPosition(room.Floor, room.Location, room.ID);
        if (location == null)
            return;
        room.Location = location;

        room.Type = type;

        // price is not kept with Enter, the admin has to type it again
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"\nThe price has to be entered again! (current price: {room.Price:C})");
        Console.ResetColor();

        decimal price;
        while (true)
        {
            Console.WriteLine("Enter room price:");
            if (Check.TryParsePrice(Console.ReadLine() ?? "", out price) && price >= 0)
                break;

            ShowMessage("Invalid price, try again.", false);
        }

        room.Price = price;

        DateTime? minimumDate = roomLogic.GetMinimumRoomChangeDate(room.ID);
        Console.WriteLine("Enter the date this room change takes effect (dd-MM-yyyy):");
        if (minimumDate.HasValue)
            Console.WriteLine($"The earliest allowed date is {minimumDate.Value:dd-MM-yyyy} (the end of the last reservation).");

        string effectiveDateInput = Console.ReadLine() ?? "";
        if (!DateTime.TryParseExact(effectiveDateInput.Trim(), "dd-MM-yyyy",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out DateTime effectiveDate))
        {
            ShowMessage("Invalid date. Enter the date as dd-MM-yyyy.", false);
            WaitForKey();
            return;
        }

        bool result = roomLogic.UpdateRoom(room, effectiveDate, out DateTime? latestReservationEnd);

        if (!result && latestReservationEnd.HasValue && effectiveDate.Date < latestReservationEnd.Value.Date)
        {
            ShowMessage($"The room change cannot take effect before {latestReservationEnd.Value:dd-MM-yyyy}, the end of the last reservation.", false);
            WaitForKey();
            return;
        }

        ShowMessage(
            result ? "Room updated successfully!" : "Failed to update room!",
            result);
        WaitForKey();
    }

    private static string ChooseMapPosition(int floor, string currentLocation, int? currentRoomId)
    {
        List<RoomModel> rooms = roomLogic.GetAllRooms();
        List<string> availableCodes = MapPositionCodes.Where(code =>
            !rooms.Any(room => room.Floor == floor && room.ID != currentRoomId &&
                string.Equals(room.Location?.Trim(), code, StringComparison.OrdinalIgnoreCase)))
            .ToList();

        if (availableCodes.Count == 0)
        {
            Console.Clear();
            ShowMessage($"There are no free map positions on floor {floor}.", false);
            WaitForKey();
            return null;
        }

        List<string> options = availableCodes.Select(code =>
            code == currentLocation ? $"{code} (current position)" : code).ToList();
        int choice = ArrowMenu.Show($"Choose a free position on floor {floor}:", options);
        return choice < 0 ? null : availableCodes[choice];
    }

    private static void DeleteRoom(RoomModel room)
    {
        Console.Clear();

        if (roomLogic.HasReservations(room.ID))
        {
            ShowMessage("This room still has reservations, so it can not be deleted.", false);
            WaitForKey();
            return;
        }

        Console.WriteLine($"Are you sure you want to delete '{room.Name}'? (y/n)");
        string answer = Console.ReadLine() ?? "";

        if (answer.Equals("y", StringComparison.OrdinalIgnoreCase))
        {
            bool result = roomLogic.DeleteRoomByID(room.ID);

            ShowMessage(
                result ? "Room deleted successfully!" : "Failed to delete room!",
                result);
        }
        else
        {
            Console.WriteLine("Deletion cancelled.");
        }
        WaitForKey();
    }

    // currentType is null when adding a new room
    private static string ChooseRoomType(string currentType)
    {
        List<RoomTypeModel> types = roomTypeLogic.GetAllRoomTypes();

        if (types.Count == 0)
        {
            Console.Clear();
            ShowMessage("There are no room types yet, add one first under 'Manage room types'.", false);
            WaitForKey();
            return null;
        }

        List<string> options = new List<string>();
        if (currentType != null)
            options.Add($"Keep current type ({currentType})");

        foreach (RoomTypeModel type in types)
            options.Add(type.Name);

        int choice = ArrowMenu.Show("Choose a room type:", options);

        if (choice == -1)
            return null;

        if (currentType != null)
        {
            if (choice == 0)
                return currentType;
            return types[choice - 1].Name;
        }

        return types[choice].Name;
    }

    private static void ManageRoomTypes()
    {
        while (true)
        {
            List<RoomTypeModel> types = roomTypeLogic.GetAllRoomTypes();

            List<string> options = new List<string>();
            foreach (RoomTypeModel type in types)
                options.Add(type.Name);
            options.Add("+ Add a room type");
            options.Add("Back");

            int choice = ArrowMenu.Show("ROOM TYPES (choose a type to delete it)", options);

            if (choice == -1 || choice == types.Count + 1)
                return;

            Console.Clear();

            if (choice == types.Count)
            {
                Console.WriteLine("Name of the new room type:");
                string name = Console.ReadLine() ?? "";

                bool added = roomTypeLogic.AddRoomType(name);
                ShowMessage(
                    added ? "Room type successfully added!" : "Room type is empty or already exists.",
                    added);
            }
            else
            {
                RoomTypeModel type = types[choice];

                if (roomTypeLogic.IsInUse(type.ID))
                {
                    ShowMessage("This room type is still used by a room, so it can not be deleted.", false);
                    WaitForKey();
                    continue;
                }

                Console.WriteLine($"Delete room type '{type.Name}'? (y/n)");

                if ((Console.ReadLine() ?? "").Equals("y", StringComparison.OrdinalIgnoreCase))
                {
                    bool deleted = roomTypeLogic.DeleteRoomType(type.ID);
                    ShowMessage(
                        deleted ? "Room type deleted!" : "Failed to delete room type!",
                        deleted);
                }
                else
                {
                    Console.WriteLine("Deletion cancelled.");
                }
            }
            WaitForKey();
        }
    }

    private static void WaitForKey()
    {
        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey();
    }

    private static void ShowMessage(string message, bool success)
    {
        Console.ForegroundColor = success
            ? ConsoleColor.Green
            : ConsoleColor.Red;

        Console.WriteLine(message);
        Console.ResetColor();
    }
}
