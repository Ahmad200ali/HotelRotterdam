using System.Globalization;

public static class Check
{
    public static bool CheckValidEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("Email cannot be empty!");
            Console.ResetColor();
            return false;
        }

        if (!email.Contains("@"))
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("Email should contain @. Please enter a valid email.");
            Console.ResetColor();
            return false;
        }

        if (!email.EndsWith(".com", StringComparison.OrdinalIgnoreCase) &&
            !email.EndsWith(".nl", StringComparison.OrdinalIgnoreCase))
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("Email should end with (.com) or (.nl). Please enter a valid email.");
            Console.ResetColor();
            return false;
        }

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Email is valid!");
        Console.ResetColor();

        return true;
    }

    public static bool CheckValidPassword(string password)
    {
        if (string.IsNullOrEmpty(password) || password.Length < 8)
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("Password must be at least 8 characters long.");
            Console.ResetColor();
            return false;
        }

        if (!password.Any(char.IsDigit))
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("Password must contain at least one number.");
            Console.ResetColor();
            return false;
        }

        if (password.All(char.IsLetterOrDigit))
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("Password must contain at least one special character (like ! or @).");
            Console.ResetColor();
            return false;
        }

        return true;
    }

    public static bool CheckValidName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("Name cannot be empty.");
            Console.ResetColor();
            return false;
        }

        return true;
    }

    public static bool CheckValidPhoneNumber(string phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(phoneNumber))
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("Phone number is required. Enter a valid Dutch number, for example 0612345678 or +31612345678.");
            Console.ResetColor();
            return false;
        }

        // Allow common visual separators, but validate the complete number after removing them.
        string normalized = phoneNumber.Trim()
            .Replace(" ", "")
            .Replace("-", "")
            .Replace("(", "")
            .Replace(")", "");

        bool validNationalNumber = normalized.Length == 10 &&
            normalized[0] == '0' && normalized.Skip(1).All(char.IsDigit);
        bool validInternationalNumber = normalized.StartsWith("+31", StringComparison.Ordinal) &&
            normalized.Length == 12 && normalized.Skip(3).All(char.IsDigit) &&
            normalized[3] != '0';

        if (!validNationalNumber && !validInternationalNumber)
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("Invalid phone number. Enter 10 digits starting with 0 (for example, 0612345678), or +31 followed by 9 digits without the leading 0 (for example, +31612345678). Only Dutch phone numbers are accepted.");
            Console.ResetColor();
            return false;
        }

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Phone number is valid!");
        Console.ResetColor();
        return true;
    }

    public static bool CheckValidDateOfBirth(string dateOfBirth)
    {
        if (!DateTime.TryParseExact(dateOfBirth, "dd-MM-yyyy",
            CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("Please enter a valid date like 31-12-2000.");
            Console.ResetColor();
            return false;
        }

        if (date > DateTime.Today)
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("Date of birth cannot be in the future.");
            Console.ResetColor();
            return false;
        }

        return true;
    }

    // reads a price the same way on every computer, both 12.50 and 12,50 are accepted
    public static bool TryParsePrice(string input, out decimal price)
    {
        input = input.Trim().Replace(',', '.');

        return decimal.TryParse(input, NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture, out price);
    }
}
