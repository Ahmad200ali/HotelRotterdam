public static class ArrowMenu
{
    // returns the index of the chosen option, or -1 when Escape is pressed
    // sections: a line with a label is drawn above the option with that index,
    // the line itself can not be selected
    public static int Show(string title, List<string> options, string? subtitle = null,
                           Dictionary<int, string>? sections = null)
    {
        int selected = 0;

        while (true)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(title);
            Console.ResetColor();
            if (!string.IsNullOrWhiteSpace(subtitle))
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine(subtitle);
                Console.ResetColor();
            }
            Console.WriteLine("Use the arrow keys and press Enter to choose (Esc = back)\n");

            for (int i = 0; i < options.Count; i++)
            {
                if (sections != null && sections.TryGetValue(i, out string? label))
                {
                    Console.ForegroundColor = ConsoleColor.DarkCyan;
                    Console.WriteLine($"── {label} {new string('─', Math.Max(3, 50 - label.Length))}");
                    Console.ResetColor();
                }

                if (i == selected)
                {
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.BackgroundColor = ConsoleColor.Gray;
                    Console.WriteLine($"> {options[i]}");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine($"  {options[i]}");
                }
            }

            ConsoleKeyInfo key = Console.ReadKey(true);

            switch (key.Key)
            {
                case ConsoleKey.UpArrow:
                    selected--;
                    if (selected < 0)
                        selected = options.Count - 1;
                    break;
                case ConsoleKey.DownArrow:
                    selected++;
                    if (selected >= options.Count)
                        selected = 0;
                    break;
                case ConsoleKey.Enter:
                    return selected;
                case ConsoleKey.Escape:
                    return -1;
            }
        }
    }
}
