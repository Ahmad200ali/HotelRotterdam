
using System;

public class ActivityManagement
{
    private static ActivityLogic _activityLogic = new ActivityLogic();
    private static ActivityTypeLogic _activityTypeLogic = new ActivityTypeLogic();

    public static void Start()
    {
        List<string> options = new List<string>
        {
            "Add activity",
            "Manage activities",
            "Manage activity types",
            "Back"
        };

        while (true)
        {
            int choice = ArrowMenu.Show("ACTIVITY MANAGEMENT", options);

            switch (choice)
            {
                case 0:
                    AddActivity();
                    break;
                case 1:
                    ManageActivities();
                    break;
                case 2:
                    ManageActivityTypes();
                    break;
                default:
                    // Back or Esc
                    return;
            }
        }
    }

    private static void AddActivity()
    {
        Console.Clear();
        Console.WriteLine("===== Add Activity =====");

        int? activityTypeId = ChooseActivityType();
        if (!activityTypeId.HasValue)
            return;

        Console.Write("Activity name: ");
        string name = Console.ReadLine()?.Trim();

        Console.Write("Description: ");
        string description = Console.ReadLine()?.Trim();

        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(description))
        {
            Console.WriteLine("Name and description are required!");
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
            return;
        }

        Console.Write("Price: ");

        if (!decimal.TryParse(Console.ReadLine(), out decimal price) || price < 0)
        {
            Console.WriteLine("Invalid price!");
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
            return;
        }

        ActivityModel activity = new ActivityModel(0, name, description, price)
        {
            ActivityTypeId = activityTypeId.Value
        };

        _activityLogic.Add(activity);

        Console.WriteLine("\nActivity added successfully!");
        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey();
    }

    private static void ManageActivities()
    {
        // after updating or deleting an activity the list of activities is shown again
        while (true)
        {
            Console.Clear();
            Console.WriteLine("===== Select an Activity =====");

            var activities = _activityLogic.GetAll();

            if (activities.Count == 0)
            {
                Console.WriteLine("No activities available.");
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
                return;
            }

            foreach (var activity in activities)
            {
                Console.WriteLine($"{activity.ID}. {activity.Name}");
            }

            Console.WriteLine("0. Back");
            Console.Write("\nSelect activity ID: ");

            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid ID!");
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
                return;
            }

            if (id == 0)
                return;

            ActivityModel selectedActivity = _activityLogic.GetByID(id);

            if (selectedActivity == null)
            {
                Console.WriteLine("Activity not found!");
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
                return;
            }

            ActivityOptions(selectedActivity);
        }
    }

    private static void ActivityOptions(ActivityModel activity)
    {
        string choice;

        do
        {
            Console.Clear();
            Console.WriteLine($"===== {activity.Name} =====");
            Console.WriteLine("1. View activity");
            Console.WriteLine("2. Update activity");
            Console.WriteLine("3. Delete activity");
            Console.WriteLine("0. Back");
            Console.Write("\nChoose an option: ");

            choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ViewActivity(activity);
                    break;

                case "2":
                    UpdateActivity(activity);
                    return;

                case "3":
                    DeleteActivity(activity);
                    return;

                case "0":
                    break;

                default:
                    Console.WriteLine("Invalid option!");
                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();
                    break;
            }

        } while (choice != "0");
    }

    private static void ViewActivity(ActivityModel activity)
    {
        Console.Clear();
        Console.WriteLine("===== Activity Details =====");
        Console.WriteLine($"ID: {activity.ID}");
        Console.WriteLine($"Name: {activity.Name}");
        Console.WriteLine($"Type: {activity.ActivityTypeName ?? "Unknown"}");
        Console.WriteLine($"Description: {activity.Description}");
        Console.WriteLine($"Price: {activity.Price:C}");
        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey();
    }

    private static void UpdateActivity(ActivityModel activity)
    {
        Console.Clear();
        Console.WriteLine("===== Update Activity =====");

        int? activityTypeId = ChooseActivityType(activity.ActivityTypeId);
        if (!activityTypeId.HasValue)
            return;

        Console.Write($"New name ({activity.Name}): ");
        string name = Console.ReadLine()?.Trim();

        Console.Write($"New description ({activity.Description}): ");
        string description = Console.ReadLine()?.Trim();

        Console.Write($"New price ({activity.Price}): ");
        string priceInput = Console.ReadLine();

        decimal updatedPrice = activity.Price;
        if (!string.IsNullOrWhiteSpace(priceInput))
        {
            if (decimal.TryParse(priceInput, out decimal price) && price >= 0)
                updatedPrice = price;
            else
            {
                Console.WriteLine("Invalid price!");
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
                return;
            }
        }

        activity.Name = string.IsNullOrWhiteSpace(name) ? activity.Name : name;
        activity.Description = string.IsNullOrWhiteSpace(description) ? activity.Description : description;
        activity.Price = updatedPrice;
        activity.ActivityTypeId = activityTypeId.Value;

        _activityLogic.Update(activity);

        Console.WriteLine("\nActivity updated successfully!");
        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey();
    }

    private static int? ChooseActivityType(int? selectedTypeId = null)
    {
        var types = _activityTypeLogic.GetAll();
        if (types.Count == 0)
        {
            Console.WriteLine("No activity types exist. Add a type first.");
            Pause();
            return null;
        }

        Console.WriteLine("\nActivity types:");
        for (int i = 0; i < types.Count; i++)
        {
            string current = selectedTypeId == types[i].ID ? " (current)" : "";
            Console.WriteLine($"{i + 1}. {types[i].Name}{current}");
        }
        if (selectedTypeId.HasValue)
            Console.WriteLine("Enter 0 to keep the current type.");
        Console.Write("Select type number: ");

        if (!int.TryParse(Console.ReadLine(), out int choice))
        {
            Console.WriteLine("Invalid choice.");
            Pause();
            return null;
        }
        if (selectedTypeId.HasValue && choice == 0)
            return selectedTypeId.Value;
        if (choice < 1 || choice > types.Count)
        {
            Console.WriteLine("Invalid choice.");
            Pause();
            return null;
        }
        return types[choice - 1].ID;
    }

    private static void ManageActivityTypes()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("===== Manage Activity Types =====");
            var types = _activityTypeLogic.GetAll();
            foreach (var type in types)
                Console.WriteLine($"{type.ID}. {type.Name}");

            Console.WriteLine("\n1. Add type");
            Console.WriteLine("2. Delete type");
            Console.WriteLine("0. Back");
            Console.Write("Choose: ");
            switch (Console.ReadLine())
            {
                case "1":
                    Console.Write("New type name: ");
                    Console.WriteLine(_activityTypeLogic.Add(Console.ReadLine())
                        ? "Type added."
                        : "Type name is empty or already exists.");
                    Pause();
                    break;
                case "2":
                    Console.Write("Enter type ID to delete: ");
                    if (int.TryParse(Console.ReadLine(), out int id))
                        Console.WriteLine(_activityTypeLogic.Delete(id)
                            ? "Type deleted."
                            : "Type could not be deleted; it may be in use or not exist.");
                    else
                        Console.WriteLine("Invalid ID.");
                    Pause();
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Invalid choice.");
                    Pause();
                    break;
            }
        }
    }

    private static void Pause()
    {
        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey();
    }

    private static void DeleteActivity(ActivityModel activity)
    {
        Console.Write($"Are you sure you want to delete {activity.Name}? (y/n): ");

        string confirmation = Console.ReadLine();

        if (confirmation?.ToLower() == "y")
        {
            bool deleted = _activityLogic.Delete(activity.ID);

            Console.WriteLine(deleted
                ? "Activity deleted successfully!"
                : "Activity could not be deleted.");
        }
        else
        {
            Console.WriteLine("Delete cancelled.");
        }
        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey();
    }
}

