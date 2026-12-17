

namespace Service.Helpers.Enums
{
    internal enum Operations
    {
        Exit = 0,

        // Tour operations
        CreateTour = 1,
        GetAllTours,
        GetTourById,
        UpdateTour,
        DeleteTour,
        SearchTours,
        FilterTours,
        GetAvailableSeats,
        GetMostBookedTours,

        // Booking operations
        CreateBooking,
        GetAllBookings,
        GetBookingById,
        UpdateBooking,
        DeleteBooking,
        GetBookingsByTour,
        SearchBookings,
        FilterBookings,
        CancelBooking,

        // User operation
        Logout
    }
}
