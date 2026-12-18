using TourBooking.Controller;
using Service.Helpers.Enums;
using Service.Helpers.Constants;
using Service.Helpers.Extensions;
using Azure;

UserController userController = new UserController();
TourController tourController = new TourController();
BookingController bookingController = new BookingController();

bool isRunning = true;
bool isLoggedIn = false;

while (isRunning)
{
    if (!isLoggedIn)
    {
        GetAuthMenu();

        Messages.SelectOperation.WriteInput();

        string? input = Console.ReadLine();

        if (input == null)
            break;

        if (!int.TryParse(input, out int authOperation))
        {
            Messages.InvalidMenuInput.WriteError();
            continue;
        }

        switch (authOperation)
        {
            case (int)LogRegOperations.Register:
                userController.Register();
                break;

            case (int)LogRegOperations.Login:
                isLoggedIn = userController.Login();
                break;

            case (int)LogRegOperations.Exit:
                isRunning = false;
                break;

            default:
                Messages.InvalidMenuInput.WriteError();
                break;
        }
    }
    else
    {
        GetMainMenu();

        Messages.SelectOperation.WriteInput();

        string? input = Console.ReadLine();

        if (input == null)
            break;

        if (!int.TryParse(input, out int operation))
        {
            Messages.InvalidMenuInput.WriteError();
            continue;
        }

        switch (operation)
        {
            case (int)Operations.CreateTour:
                tourController.CreateTour();
                break;

            case (int)Operations.GetAllTours:
                tourController.GetAllTours();
                break;

            case (int)Operations.GetTourById:
                tourController.GetTourById();
                break;

            case (int)Operations.UpdateTour:
                tourController.UpdateTour();
                break;

            case (int)Operations.DeleteTour:
                tourController.DeleteTour();
                break;

            case (int)Operations.SearchTours:
                tourController.SearchTours();
                break;

            case (int)Operations.FilterTours:
                tourController.FilterTours();
                break;

            case (int)Operations.GetAvailableSeats:
                tourController.GetAvailableSeats();
                break;

            case (int)Operations.GetMostBookedTours:
                tourController.GetMostBookedTours();
                break;

            case (int)Operations.CreateBooking:
                bookingController.CreateBooking();
                break;

            case (int)Operations.GetAllBookings:
                bookingController.GetAllBookings();
                break;

            case (int)Operations.GetBookingById:
                bookingController.GetBookingById();
                break;

            case (int)Operations.UpdateBooking:
                bookingController.UpdateBooking();
                break;

            case (int)Operations.DeleteBooking:
                bookingController.DeleteBooking();
                break;

            case (int)Operations.GetBookingsByTour:
                bookingController.GetBookingsByTour();
                break;

            case (int)Operations.SearchBookings:
                bookingController.SearchBookings();
                break;

            case (int)Operations.FilterBookings:
                bookingController.FilterBookings();
                break;

            case (int)Operations.CancelBooking:
                bookingController.CancelBooking();
                break;

            case (int)Operations.Logout:
                isLoggedIn = false;
                Messages.LogoutSuccessful.WriteSuccess();
                break;

            case (int)Operations.Exit:
                isRunning = false;
                break;

            default:
                Messages.InvalidMenuInput.WriteError();
                break;
        }
    }
}

Messages.ApplicationClosed.WriteSuccess();


static void GetAuthMenu()
{
    Console.WriteLine();

    Messages.AuthMenuTitle.WriteTitle();

    "1. Register".WriteInfo();
    "2. Login".WriteInfo();
    "0. Exit".WriteWarning();

    Console.WriteLine();
}


static void GetMainMenu()
{
    Console.WriteLine();

    Messages.MainMenuTitle.WriteTitle();

    "========== TOUR OPERATIONS ==========".WriteTitle();

    "1. Create Tour".WriteInfo();
    "2. Get All Tours".WriteInfo();
    "3. Get Tour By Id".WriteInfo();
    "4. Update Tour".WriteInfo();
    "5. Delete Tour".WriteInfo();
    "6. Search Tours".WriteInfo();
    "7. Filter Tours".WriteInfo();
    "8. Get Available Seats".WriteInfo();
    "9. Get Most Booked Tours".WriteInfo();

    Console.WriteLine();

    "========== BOOKING OPERATIONS ==========".WriteTitle();

    "10. Create Booking".WriteInfo();
    "11. Get All Bookings".WriteInfo();
    "12. Get Booking By Id".WriteInfo();
    "13. Update Booking".WriteInfo();
    "14. Delete Booking".WriteInfo();
    "15. Get Bookings By Tour".WriteInfo();
    "16. Search Bookings".WriteInfo();
    "17. Filter Bookings".WriteInfo();
    "18. Cancel Booking".WriteInfo();

    Console.WriteLine();

    "========== ACCOUNT OPERATIONS ==========".WriteTitle();

    "19. Logout".WriteWarning();
    "0. Exit".WriteWarning();

    Console.WriteLine();
}