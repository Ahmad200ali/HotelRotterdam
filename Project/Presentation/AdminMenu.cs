public static class AdminMenu
{
    public static void Start(UserModel employee)
    {
        List<string> options = new List<string>
        {
            "Manage rooms",
            "Manage dishes",
            "Manage activities",
            "Check-in / check-out guests",
            "Log out"
        };

        while (true)
        {
            int choice = ArrowMenu.Show($"WELCOME {employee.FullName} (ADMIN)".ToUpper(), options);

            switch (choice)
            {
                case 0:
                    Room.Start();
                    break;
                case 1:
                    DishManagement.Start();
                    break;
                case 2:
                    ActivityManagement.Start();
                    break;
                case 3:
                    CheckInMenu.Start();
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
}
