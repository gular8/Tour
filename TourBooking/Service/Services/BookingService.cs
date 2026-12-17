using Domain.Enums;
using Domain.Models;
using Service.Services.IServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Services
{
    internal class BookingService : IBookingService
    {
        public void CancelBooking(int? bookingId)
        {
            throw new NotImplementedException();
        }

        public void Create(Booking booking)
        {
            throw new NotImplementedException();
        }

        public void Delete(int? id)
        {
            throw new NotImplementedException();
        }

        public List<Booking> FilterBookings(BookingStatus? status, DateTime? startDate, DateTime? endDate, string? sortDirection)
        {
            throw new NotImplementedException();
        }

        public List<Booking> GetAll()
        {
            throw new NotImplementedException();
        }

        public List<Booking> GetBookingsByTour(int? tourId)
        {
            throw new NotImplementedException();
        }

        public Booking GetById(int? id)
        {
            throw new NotImplementedException();
        }

        public List<Booking> SearchBookings(string? customerName)
        {
            throw new NotImplementedException();
        }

        public void Update(int? id, string? customerName, int? seatCount)
        {
            throw new NotImplementedException();
        }
    }
}
