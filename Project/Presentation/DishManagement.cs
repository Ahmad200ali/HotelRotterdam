
using System;
using System.Globalization;

public class DishManagement
{
    private static DishLogic _dishLogic = new DishLogic();
    private static DishTypeLogic _dishTypeLogic = new DishTypeLogic();

    public static void Start()
    {
        List<string> options = new List<string>
        {
            "Add dish",
            "Manage dishes",
            "Manage dish types",
            "Back"
        };

        while (true)
        {
            int choice = ArrowMenu.Show("DISH MANAGEMENT", options);

            switch (choice)
            {
                case 0:
                    AddDish();
                    break;
                case 1:
                    ManageDishes();
                    break;
                case 2:
                    ManageDishTypes();
                    break;
                default:
                    // Back or Esc
                    return;
            }
        }
    }

    private static void AddDish()
    {
        Console.Clear();
        Console.WriteLine("===== Add Dish =====");

        if (_dishTypeLogic.GetAllDishTypes().Count == 0)
        {
            Console.WriteLine("There are no dish types yet. Add one first under 'Manage dish types'.");
            Pause();
            return;
        }

        Console.Write("Dish name: ");
        string name = Console.ReadLine();

        string type = ChooseDishType("Choose the type for " + name);

        if (type == null)
            return;

        Console.Clear();
        Console.WriteLine("===== Add Dish =====");
        Console.WriteLine($"Dish name: {name}");
        Console.WriteLine($"Dish type: {type}");

        Console.Write("Description: ");
        string description = Console.ReadLine();

        Console.Write("Price: ");

        if (!TryParseDishPrice(Console.ReadLine(), out double price) || price < 0)
        {
            Console.WriteLine("Invalid price!");
            Pause();
            return;
        }

        DishModel dish = new DishModel(
            0, name, type, description, Math.Round(price, 2)
        );

        bool added = _dishLogic.Add(dish);

        Console.WriteLine(added
            ? "\nDish added successfully!"
            : "\nCould not add the dish, a dish needs a name.");
        Pause();
    }

    private static void ManageDishes()
    {
        // after updating or deleting a dish the list of dishes is shown again
        while (true)
        {
            Console.Clear();
            Console.WriteLine("===== Select a Dish =====");

            var dishes = _dishLogic.GetAll();

            if (dishes.Count == 0)
            {
                Console.WriteLine("No dishes available.");
                Pause();
                return;
            }

            foreach (var dish in dishes)
            {
                Console.WriteLine($"{dish.ID}. {dish.Name}");
            }

            Console.WriteLine("0. Back");
            Console.Write("\nSelect dish ID: ");

            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid ID!");
                Pause();
                return;
            }

            if (id == 0)
                return;

            DishModel selectedDish = _dishLogic.GetByID(id);

            if (selectedDish == null)
            {
                Console.WriteLine("Dish not found!");
                Pause();
                return;
            }

            DishOptions(selectedDish);
        }
    }

    private static void DishOptions(DishModel dish)
    {
        string choice;

        do
        {
            Console.Clear();
            Console.WriteLine($"===== {dish.Name} =====");
            Console.WriteLine("1. View dish");
            Console.WriteLine("2. Update dish");
            Console.WriteLine("3. Delete dish");
            Console.WriteLine("0. Back");
            Console.Write("\nChoose an option: ");

            choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ViewDish(dish);
                    break;

                case "2":
                    UpdateDish(dish);
                    return;

                case "3":
                    DeleteDish(dish);
                    return;

                case "0":
                    break;

                default:
                    Console.WriteLine("Invalid option!");
                    Pause();
                    break;
            }

        } while (choice != "0");
    }

    private static void ViewDish(DishModel dish)
    {
        Console.Clear();
        Console.WriteLine("===== Dish Details =====");
        Console.WriteLine($"ID: {dish.ID}");
        Console.WriteLine($"Name: {dish.Name}");
        Console.WriteLine($"Type: {dish.Type}");
        Console.WriteLine($"Description: {dish.Description}");
        Console.WriteLine($"Price: {dish.Price:C}");
        Console.WriteLine($"Available: {(dish.IsAvailable ? "Yes" : "No")}");

        Pause();
    }

    private static void UpdateDish(DishModel dish)
    {
        Console.Clear();
        Console.WriteLine("===== Update Dish =====");
        Console.WriteLine("Press Enter to keep the value shown between parentheses.");

        Console.Write($"New name ({dish.Name}): ");
        string name = Console.ReadLine() ?? "";

        string type = ChooseDishType("Choose the type for " + dish.Name, dish.Type);

        if (type == null)
            return;

        Console.Clear();
        Console.WriteLine("===== Update Dish =====");
        Console.WriteLine("Press Enter to keep the value shown between parentheses.");
        Console.WriteLine($"New name ({dish.Name}): {(string.IsNullOrWhiteSpace(name) ? dish.Name : name)}");
        Console.WriteLine($"Type: {type}");

        Console.Write($"New description ({dish.Description}): ");
        string description = Console.ReadLine() ?? "";

        double price;
        while (true)
        {
            Console.Write($"New price (current: € {dish.Price:0.00}; enter a new price): ");
            string priceInput = Console.ReadLine() ?? "";
            if (!string.IsNullOrWhiteSpace(priceInput)
                && TryParseDishPrice(priceInput, out price)
                && price >= 0)
                break;

            Console.WriteLine("Enter a valid new price (zero or higher). Pressing Enter keeps you here.");
        }

        Console.Write($"Available? (y/n, current: {(dish.IsAvailable ? "Yes" : "No")}): ");
        string availability = Console.ReadLine();

        if (!string.IsNullOrWhiteSpace(name))
            dish.Name = name;

        if (!string.IsNullOrWhiteSpace(type))
            dish.Type = type;

        if (!string.IsNullOrWhiteSpace(description))
            dish.Description = description;

        dish.Price = Math.Round(price, 2);

        if (availability?.ToLower() == "y")
            dish.IsAvailable = true;
        else if (availability?.ToLower() == "n")
            dish.IsAvailable = false;

        bool updated = _dishLogic.Update(dish);

        Console.WriteLine(updated
            ? "\nDish updated successfully!"
            : "\nCould not update the dish.");
        Pause();
    }

    private static void DeleteDish(DishModel dish)
    {
        Console.Write($"Are you sure you want to delete {dish.Name}? (y/n): ");

        string confirmation = Console.ReadLine();

        if (confirmation?.ToLower() == "y")
        {
            bool deleted = _dishLogic.Delete(dish.ID);

            Console.WriteLine(deleted
                ? "Dish deleted successfully!"
                : "Dish could not be deleted.");
        }
        else
        {
            Console.WriteLine("Delete cancelled.");
        }

        Pause();
    }

    // returns the chosen type, or null when the admin goes back
    // when currentType is given, the admin can also keep that type
    private static string ChooseDishType(string title, string currentType = null)
    {
        List<DishTypeModel> types = _dishTypeLogic.GetAllDishTypes();

        if (types.Count == 0)
        {
            Console.WriteLine("\nThere are no dish types yet. Add one first under 'Manage dish types'.");

            if (currentType != null)
            {
                Console.WriteLine($"The dish keeps its current type: {currentType}");
                Pause();
                return currentType;
            }

            Pause();
            return null;
        }

        List<string> options = types.Select(t => t.Name).ToList();

        if (currentType != null)
            options.Insert(0, $"Keep current type ({currentType})");

        int choice = ArrowMenu.Show(title, options);

        if (choice == -1)
            return null;

        if (currentType != null)
            return choice == 0 ? currentType : types[choice - 1].Name;

        return types[choice].Name;
    }

    private static void ManageDishTypes()
    {
        while (true)
        {
            List<DishTypeModel> types = _dishTypeLogic.GetAllDishTypes();

            List<string> options = types
                .Select(t => _dishTypeLogic.IsInUse(t.ID) ? $"{t.Name} (used by dishes)" : t.Name)
                .ToList();
            options.Add("+ Add dish type");
            options.Add("Back");

            int choice = ArrowMenu.Show("DISH TYPES (choose a type to change or delete it)", options);

            if (choice == -1 || choice == types.Count + 1)
                return;

            if (choice == types.Count)
                AddDishType();
            else
                DishTypeOptions(types[choice]);
        }
    }

    private static void AddDishType()
    {
        Console.Clear();
        Console.WriteLine("===== Add Dish Type =====");
        Console.Write("Name of the new type: ");

        Console.WriteLine(_dishTypeLogic.AddDishType(Console.ReadLine())
            ? "\nDish type added."
            : "\nCould not add the type, the name is empty or already exists.");
        Pause();
    }

    private static void DishTypeOptions(DishTypeModel type)
    {
        int choice = ArrowMenu.Show($"DISH TYPE: {type.Name}",
            new List<string> { "Change name", "Delete", "Back" });

        if (choice == 0)
        {
            Console.Clear();
            Console.WriteLine("===== Change Dish Type =====");
            Console.Write($"New name ({type.Name}): ");

            Console.WriteLine(_dishTypeLogic.UpdateDishType(type.ID, Console.ReadLine())
                ? "\nDish type changed. Dishes with this type use the new name."
                : "\nCould not change the type, the name is empty or already exists.");
            Pause();
        }
        else if (choice == 1)
        {
            if (_dishTypeLogic.IsInUse(type.ID))
            {
                Console.Clear();
                Console.WriteLine($"'{type.Name}' is still used by a dish, so it can not be deleted.");
                Pause();
                return;
            }

            Console.Clear();
            Console.Write($"Are you sure you want to delete '{type.Name}'? (y/n): ");

            if (Console.ReadLine()?.ToLower() != "y")
                return;

            Console.WriteLine(_dishTypeLogic.DeleteDishType(type.ID)
                ? "\nDish type deleted."
                : "\nCould not delete the dish type.");
            Pause();
        }
    }

    private static void Pause()
    {
        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey();
    }

    private static bool TryParseDishPrice(string input, out double price)
    {
        return double.TryParse(
            input?.Trim().Replace(',', '.') ?? "",
            NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture,
            out price);
    }
}
