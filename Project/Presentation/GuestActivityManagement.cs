
using System;

public class GuestActivityManagement
{
    private static ActivityLogic _activityLogic = new ActivityLogic();
    private static UserActivityLogic _userActivityLogic = new UserActivityLogic();

    public static void Start(UserModel guest)
    {
        List<string> options = new List<string>
        {
            "Book an activity",
            "My activities",
            "Back"
        };

        while (true)
        {
            int choice = ArrowMenu.Show("ACTIVITIES", options);

            switch (choice)
            {
                case 0:
                    SelectActivity(guest);
                    break;
                case 1:
                    ViewMyActivities(guest);
                    break;
                default:
                    // Back or Esc
                    return;
            }
        }
    }

    private static void SelectActivity(UserModel guest)
    {
        PriceSort sort = PriceSort.Default;

        // after booking or going back from an activity the list is shown again
        while (true)
        {
            List<ActivityModel> activities = ActivityLogic.SortByPrice(_activityLogic.GetAll(), sort);

            if (activities.Count == 0)
            {
                Console.Clear();
                Console.WriteLine("No activities available.");
                Pause();
                return;
            }

            // the first option changes the sorting, the activities come after it
            List<string> options = new List<string> { $"Sort by price: {PriceSortLogic.Label(sort)}" };
            options.AddRange(activities
                .Select(a => $"{a.Name} - {a.Price:C}" +
                             (_userActivityLogic.IsBooked(guest.Id, a.ID) ? " (booked)" : "")));
            options.Add("Back");

            int choice = ArrowMenu.Show("BOOK AN ACTIVITY (choose an activity)", options);

            if (choice == -1 || choice == activities.Count + 1)
                return;

            if (choice == 0)
            {
                sort = PriceSortLogic.Next(sort);
                continue;
            }

            ActivityOptions(activities[choice - 1], guest);
        }
    }

    private static void ActivityOptions(ActivityModel activity, UserModel guest)
    {
        string title = $"{activity.Name}\n" +
                       $"Type: {activity.ActivityTypeName ?? "Unknown"}\n" +
                       $"Description: {activity.Description}\n" +
                       $"Price: {activity.Price:C}";

        int choice = ArrowMenu.Show(title, new List<string> { "Book this activity", "Back" });

        if (choice == 0)
            BookActivity(activity, guest);
    }

    private static void BookActivity(ActivityModel activity, UserModel guest)
    {
        Console.Clear();

        if (_userActivityLogic.IsBooked(guest.Id, activity.ID))
        {
            Console.WriteLine($"You have already booked {activity.Name}.");
            Pause();
            return;
        }

        Console.Write($"Book {activity.Name} for {activity.Price:C}? (y/n): ");

        if (Console.ReadLine()?.ToLower() != "y")
            return;

        if (!_userActivityLogic.BookActivity(guest.Id, activity))
        {
            Console.WriteLine("\nCould not book the activity.");
            Pause();
            return;
        }

        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("=== Booking Confirmation ===");
        Console.ResetColor();
        Console.WriteLine("Your activity is booked!\n");
        Console.WriteLine($"Activity: {activity.Name}");
        Console.WriteLine($"Description: {activity.Description}");
        Console.WriteLine($"Price: {activity.Price:C}");
        Console.WriteLine("\nYou can always find this booking under 'My activities'.");
        Pause();
    }

    private static void ViewMyActivities(UserModel guest)
    {
        Console.Clear();
        Console.WriteLine("===== My Booked Activities =====");

        var bookings = _userActivityLogic.GetByUserID(guest.Id);

        if (bookings.Count == 0)
        {
            Console.WriteLine("You haven't booked any activities yet.");
            Pause();
            return;
        }

        foreach (var booking in bookings)
        {
            ActivityModel activity =
                _activityLogic.GetByID(booking.Activity_Id);

            if (activity != null)
            {
                Console.WriteLine("-------------------------");
                Console.WriteLine($"Number: {activity.ID}");
                Console.WriteLine($"Name: {activity.Name}");
                Console.WriteLine($"Description: {activity.Description}");
                Console.WriteLine($"Price: {activity.Price:C}");
            }
        }

        Console.WriteLine("-------------------------");
        Console.WriteLine("0. Back");
        Console.Write("\nEnter an Number to cancel a booking: ");

        if (!int.TryParse(Console.ReadLine(), out int activityId))
        {
            Console.WriteLine("Invalid Number!");
            Pause();
            return;
        }

        if (activityId == 0)
            return;

        UserActivityModel selectedBooking =
            bookings.Find(b => b.Activity_Id == activityId);

        if (selectedBooking == null)
        {
            Console.WriteLine("You haven't booked this activity!");
            Pause();
            return;
        }

        ActivityModel selectedActivity =
            _activityLogic.GetByID(activityId);

        if (selectedActivity == null)
        {
            Console.WriteLine("Activity not found!");
            Pause();
            return;
        }

        Console.Write($"\nAre you sure you want to cancel {selectedActivity.Name}? (y/n): ");

        if (Console.ReadLine()?.ToLower() != "y")
        {
            Console.WriteLine("Cancellation aborted.");
            Pause();
            return;
        }

        bool success = _userActivityLogic.DeleteByID(selectedBooking.Id);

        Console.WriteLine(success
            ? "\nActivity booking successfully cancelled!"
            : "\nCould not cancel activity booking.");

        Pause();
    }

    private static void Pause()
    {
        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey();
    }
}
