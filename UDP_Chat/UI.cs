using System;

public static class UI
{
    public const ConsoleColor InputColor = ConsoleColor.Cyan;

    public const ConsoleColor InfoColor     = ConsoleColor.Gray;
    public const ConsoleColor SystemColor   = ConsoleColor.Blue;
    public const ConsoleColor ErrorColor    = ConsoleColor.Red;
    public const ConsoleColor WarningColor  = ConsoleColor.Yellow;
    public const ConsoleColor IncomingColor = ConsoleColor.Green;
    public const ConsoleColor SentColor     = ConsoleColor.Magenta;
    public const ConsoleColor TimeColor     = ConsoleColor.DarkGray;
    public const ConsoleColor TextColor     = ConsoleColor.White;

    private static readonly object _lock = new();

    public static int ReadInt(string prompt)
    {
        while (true)
        {
            var s = ReadLine(prompt);
            if (int.TryParse(s, out int v) && v > 0 && v < 65536)
                return v;
            PrintError("Нужно число от 1 до 65535 (используй > 1024, например 5001).");
        }
    }

    public static string ReadString(string prompt, string def)
    {
        var s = ReadLine(prompt);
        return string.IsNullOrWhiteSpace(s) ? def : s;
    }

    public static string? ReadLine(string prompt)
    {
        WriteColored((InputColor, prompt));
        return Console.ReadLine();
    }


    public static void PrintInfo(string text)
        => WriteColored((InfoColor, text + Environment.NewLine));

    public static void PrintSystem(string text)
        => WriteColored((SystemColor, text + Environment.NewLine));

    public static void PrintError(string text)
        => WriteColored((ErrorColor, text + Environment.NewLine));

    public static void PrintWarning(string text)
        => WriteColored((WarningColor, text + Environment.NewLine));

    public static void PrintSent(string text)
        => WriteColored(
            (TimeColor, $"[{DateTime.Now:HH:mm:ss}] "),
            (SentColor, "[Вы]: "),
            (TextColor, text + Environment.NewLine));

    public static void PrintIncoming(string sender, string text)
        => WriteColored(
            (TimeColor, Environment.NewLine + $"[{DateTime.Now:HH:mm:ss}] "),
            (IncomingColor, $"[{sender}]: "),
            (TextColor, text + Environment.NewLine));

    public static void PrintHelp()
    {
        PrintSystem("=== Доступные команды ===");
        WriteColored((InfoColor, "  /help    — справка" + Environment.NewLine));
        WriteColored((InfoColor, "  /history — история сообщений" + Environment.NewLine));
        WriteColored((InfoColor, "  /exit    — выход" + Environment.NewLine));
    }

    private static void WriteColored(params (ConsoleColor color, string text)[] parts)
    {
        lock (_lock)
        {
            var prev = Console.ForegroundColor;
            try
            {
                foreach (var (color, text) in parts)
                {
                    Console.ForegroundColor = color;
                    Console.Write(text);
                }
            }
            finally
            {
                Console.ForegroundColor = prev;
            }
        }
    }
}