

using Domain.Common;

namespace Domain.Models
{
    public class Booking : BaseEntity
    {
        public int TourId { get; set; }
        public string CustomerName { get; set; }
        public int SeatConut { get; set; }
        public bool Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public Tour Tour { get; set; }
    }
}
