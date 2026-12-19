namespace Booking_System.Helpers
{
    public static class ConsoleHelper
    {
        public static void Success(string message)
        {
            WriteColor(message, ConsoleColor.Green);
        }

        public static void Error(string message)
        {
            WriteColor(message, ConsoleColor.Red);
        }

        public static void Warning(string message)
        {
            WriteColor(message, ConsoleColor.Yellow);
        }

        public static void Header(string message)
        {
            WriteColor(message, ConsoleColor.Cyan);
        }

        private static void WriteColor(string message, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(message);
            Console.ResetColor();
        }
        public static void WriteLine(string message, ConsoleColor color = ConsoleColor.White)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(message);
            Console.ResetColor();
        }
    }
}