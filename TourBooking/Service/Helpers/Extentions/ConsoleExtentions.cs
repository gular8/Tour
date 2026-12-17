namespace Service.Helpers.Extensions
{
    public static class ConsoleExtensions
    {
        public static void WriteColored(this string message, ConsoleColor color)
        {
            ConsoleColor previousColor = Console.ForegroundColor;

            try
            {
                Console.ForegroundColor = color;
                Console.WriteLine(message);
            }
            finally
            {
                Console.ForegroundColor = previousColor;
            }
        }

        public static void WriteSuccess(this string message)
        {
            message.WriteColored(ConsoleColor.Green);
        }

        public static void WriteError(this string message)
        {
            message.WriteColored(ConsoleColor.Red);
        }

        public static void WriteWarning(this string message)
        {
            message.WriteColored(ConsoleColor.Yellow);
        }

        public static void WriteInfo(this string message)
        {
            message.WriteColored(ConsoleColor.Cyan);
        }

        public static void WriteInput(this string message)
        {
            message.WriteColored(ConsoleColor.DarkCyan);
        }

        public static void WriteTitle(this string message)
        {
            message.WriteColored(ConsoleColor.Magenta);
        }
    }
}