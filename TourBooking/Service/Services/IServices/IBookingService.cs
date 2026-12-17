

using Domain.Enums;
using Domain.Models;

namespace Service.Services.IServices
{
    public interface IBookingService
    {
        void Create(Booking booking);

        List<Booking> GetAll();

        Booking GetById(int? id);

        void Update(int? id, string? customerName, int? seatCount);

        void Delete(int? id);

        // Additional Methods
        List<Booking> GetBookingsByTour(int? tourId);

        List<Booking> SearchBookings(string? customerName);

        List<Booking> FilterBookings(
            BookingStatus? status,
            DateTime? startDate,
            DateTime? endDate,
            string? sortDirection);

        void CancelBooking(int? bookingId);
    }
}

