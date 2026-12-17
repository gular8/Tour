

using Domain.Common;
using Domain.Enums;

namespace Domain.Models
{
    public class Booking : BaseEntity
    {
        public int TourId { get; set; }
        public string CustomerName { get; set; }
        public int SeatCount { get; set; }
        public Tour Tour { get; set; }
        public decimal TotalPrice { get; set; }
        public BookingStatus Status { get; set; } = BookingStatus.Active;

    }
}
