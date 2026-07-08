using System;

namespace SmartLearnApp.Logging
{
    public enum LogLevel
    {
        Debug,
        Info,
        Warning,
        Error,
        Critical
    }

    public static class Logger
    {
        public static void Info(string category, string message, string username = "System")
        {
            Console.WriteLine($"[INFO] [{category}] {username}: {message}");
        }

        public static void Warning(string category, string message, string username = "System")
        {
            Console.WriteLine($"[WARNING] [{category}] {username}: {message}");
        }

        public static void Error(string category, string message, Exception? ex = null, string username = "System")
        {
            Console.WriteLine($"[ERROR] [{category}] {username}: {message}");

            if (ex != null)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public static void Debug(string category, string message, string username = "System")
        {
            Console.WriteLine($"[DEBUG] [{category}] {username}: {message}");
        }
    }
}