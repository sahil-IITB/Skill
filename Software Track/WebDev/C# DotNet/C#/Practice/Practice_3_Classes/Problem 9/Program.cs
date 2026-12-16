LogManager.DisplayLog("Executed", 200);
LogManager.DisplayLog(400, "Failed");


class LogManager
{
    public static void DisplayLog(string message, int code)
    {
        Console.WriteLine($"{message} | Code : {code}");
    }

    public static void DisplayLog(int code, string message)
    {
        Console.WriteLine($"Code : {code} | {message}");
    }
}