using Service.Helpers.Extensions;

namespace Service.Helpers.Visualizations
{
    public static class SeatMapHelper
    {
        public static void ShowSeatMap(
            string tourName,
            int capacity,
            int availableSeats)
        {
            int reservedSeats = capacity - availableSeats;

            Console.WriteLine();

            $"========== {tourName.ToUpper()} =========="
                .WriteTitle();

            "             BUS SEAT MAP".WriteTitle();

            Console.WriteLine("     _______________________");
            Console.WriteLine("    /                       \\");
            Console.WriteLine("   |  (O) DRIVER      DOOR   |");
            Console.WriteLine("   |-------------------------|");

            for (int i = 1; i <= capacity; i++)
            {
                if ((i - 1) % 4 == 0)
                    Console.Write("   |  ");

                ConsoleColor previousColor =
                    Console.ForegroundColor;

                try
                {
                    Console.ForegroundColor =
                        i <= reservedSeats
                            ? ConsoleColor.Red
                            : ConsoleColor.Green;

                    Console.Write($"[{i:D2}] ");
                }
                finally
                {
                    Console.ForegroundColor = previousColor;
                }

                if (i % 4 == 2)
                    Console.Write("   ");

                if (i % 4 == 0)
                    Console.WriteLine("|");
                else if (i == capacity)
                {
                    int remainingSeats = 4 - i % 4;

                    Console.Write(new string(' ',
                        remainingSeats * 5));

                    if (i % 4 == 1)
                        Console.Write("   ");

                    Console.WriteLine("|");
                }
            }

            Console.WriteLine("   |_________________________|");
            Console.WriteLine("              REAR");

            Console.WriteLine();

            $"Available seats: {availableSeats}".WriteSuccess();
            $"Reserved seats: {reservedSeats}".WriteError();
            $"Total capacity: {capacity}".WriteInfo();

            "Seat positions are illustrative only.".WriteWarning();

            Console.WriteLine();
        }
    }
}