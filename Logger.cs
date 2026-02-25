using System; 
Режим вывода команд на экран (ECHO) включен.
public static class Logger 
{ 
    public static void Log(string message) 
    { 
        Console.WriteLine($"[LOG] {message}"); 
    } 
Режим вывода команд на экран (ECHO) включен.
    public static void Error(string message) 
    { 
        Console.WriteLine($"[ERROR] {message}"); 
    } 
} 
