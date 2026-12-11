public static class GuestMenu
{
    private static readonly ActivityLogic activityLogic = new ActivityLogic();
    private static readonly RoomLogic roomLogic = new RoomLogic();

    public static void Start(UserModel guest)
    {
        List<string> options = new List<string>
        {
            "Reservations",
            "Room service",
            "Activities",
            "Hotel floor plan",
            "Log out"
        };

        while (true)
        {
            int choice = ArrowMenu.Show($"WELCOME {guest.FullName}".ToUpper().Trim(), options);

            switch (choice)
            {
                case 0:
                    HotelReservationMenu.Start(guest);
                    break;
                case 1:
                    GuestDishManagement.Start(guest);
                    break;
                case 2:
                    GuestActivityManagement.Start(guest);
                    break;
                case 3:
                    ShowFloorPlan();
                    Console.WriteLine("\nPress any key to return to the guest menu.");
                    Console.ReadKey();
                    break;

                case 4:
                    Console.Clear();
                    Console.WriteLine("Succesfully logged out");
                    Console.WriteLine("Press a key to continue");
                    Console.ReadLine();
                    return;
                default:
                    Console.WriteLine("Invalid option");
                    Console.WriteLine("Press a key to continue");
                    Console.ReadLine();
                    // Log out or Esc
                    break;
            }
        }
    }

   private static void ShowFloorPlan()
    {
        Console.Clear();
        List<RoomModel> rooms = roomLogic.GetAllRooms();
        List<ActivityModel> activities = activityLogic.GetAll();

        // Each room slot uses its Location value from the database (B1, C1, A1, D1-D10).
        // The layout is jagged to keep the same asymmetrical shape as the hotel plan.
        string[][] layout =
        {
            new[] { "!STAIRS", "", "C1", "C2" },
            new[] { "B1", "!CORRIDOR", "C3", "C4" },
            new[] { "B2", "!CORRIDOR", "C5", "!LIFT" },
            new[] { "B3", "!SNACKS", "!MAINT.", "D1", "D2", "D3", "D4" },
            new[] { "A1", "D5", "D6", "D7", "D8", "D9", "D10", "!STAIRS" }
        };
        const int cellWidth = 14;

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("HOTEL ROOM LAYOUT   N ^");
        Console.ResetColor();
        if (rooms.Count == 0)
            Console.WriteLine("No rooms are registered in the database.");

        foreach (int floor in rooms.Select(room => room.Floor).Distinct().OrderBy(value => value))
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"\nFLOOR {floor}");
            Console.ResetColor();
            HashSet<int> shownRoomIds = new();

            for (int rowIndex = 0; rowIndex < layout.Length; rowIndex++)
            {
                string[] row = layout[rowIndex];
                int indentation = rowIndex == 0 ? cellWidth * 2 : rowIndex == 1 || rowIndex == 2 ? cellWidth : 0;
                List<RoomModel?> slotRooms = new();
                foreach (string slot in row)
                {
                    RoomModel? roomInSlot = string.IsNullOrEmpty(slot) || slot.StartsWith("!")
                        ? null
                        : rooms.FirstOrDefault(item => item.Floor == floor &&
                            string.Equals(item.Location?.Trim(), slot, StringComparison.OrdinalIgnoreCase));
                    slotRooms.Add(roomInSlot);
                    if (roomInSlot != null) shownRoomIds.Add(roomInSlot.ID);
                }

                Console.Write(new string(' ', indentation));
                string border = "+" + string.Join("+", row.Select(_ => new string('-', cellWidth))) + "+";
                Console.WriteLine(border);

                // Three consistent lines per cell keep room numbers readable.
                for (int line = 0; line < 3; line++)
                {
                    Console.Write(new string(' ', indentation));
                    Console.Write("|");
                    for (int i = 0; i < row.Length; i++)
                    {
                        string value = "";
                        if (!string.IsNullOrEmpty(row[i]))
                        {
                            if (row[i].StartsWith("!"))
                                value = line == 1 ? row[i][1..] : "";
                            else if (slotRooms[i] == null)
                                value = line == 0 ? row[i] : "";
                            else if (line == 0)
                                value = row[i];
                            else if (line == 1)
                                value = $"ROOM {slotRooms[i]!.Name}";
                            else
                                value = slotRooms[i]!.Type;
                        }
                        Console.Write(Center(value, cellWidth) + "|");
                    }
                    Console.WriteLine();
                }
            }
            Console.WriteLine("+" + string.Join("+", layout[^1].Select(_ => new string('-', cellWidth))) + "+");

            List<RoomModel> unplacedRooms = rooms.Where(room => room.Floor == floor &&
                !shownRoomIds.Contains(room.ID)).ToList();
            if (unplacedRooms.Count > 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Rooms not shown in a map slot (check Location or duplicate positions):");
                Console.ResetColor();
                foreach (RoomModel room in unplacedRooms)
                    Console.WriteLine($"  Room {room.Name} | Type: {room.Type} | Location: {room.Location}");
            }
        }

        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("Room position codes: A1, B1-B3, C1-C5, D1-D10. Set the code in the room's Location field.");
        Console.ResetColor();

        Console.ForegroundColor = ConsoleColor.Blue;
        Console.WriteLine("\n[ HOTEL GARDEN ]  [ MAIN ENTRANCE ]  [ PARKING ]  [ SWIMMING POOL ]");
        Console.ResetColor();

        if (activities.Count > 0)
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("+--------------------------------------------------------------+");
            Console.WriteLine($"|{Center("ACTIVITIES", 62)}|");
            Console.WriteLine("+--------------------+--------------------+--------------------+");

            for (int i = 0; i < activities.Count; i += 3)
            {
                string first = activities[i].Name;
                string second = i + 1 < activities.Count ? activities[i + 1].Name : "";
                string third = i + 2 < activities.Count ? activities[i + 2].Name : "";
                Console.WriteLine($"|{Center(first, 20)}|{Center(second, 20)}|{Center(third, 20)}|");
                Console.WriteLine("+--------------------+--------------------+--------------------+");
            }
            Console.ResetColor();
        }
    }

    private static string Center(string text, int width)
    {
        if (text.Length > width - 2)
            text = text.Substring(0, width - 2);

        int leftPadding = (width - text.Length) / 2;
        return new string(' ', leftPadding) + text + new string(' ', width - text.Length - leftPadding);
    }

}

