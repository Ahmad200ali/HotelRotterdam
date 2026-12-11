public static class LogoutPrompt
{
    // asks the user to confirm, returns true when the user logs out
    public static bool Confirm()
    {
        int choice = ArrowMenu.Show("Are you sure you want to log out?",
            new List<string> { "Yes, log out", "No, go back" });

        // Esc or "No" keeps the user logged in
        if (choice != 0)
            return false;

        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Successfully logged out.");
        Console.ResetColor();
        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey(true);
        return true;
    }
}
