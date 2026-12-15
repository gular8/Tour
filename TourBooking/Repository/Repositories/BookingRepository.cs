

using Domain.Models;
using Repository.Repositories.IRepositories;

namespace Repository.Repositories
{
    public class BookingRepository :BaseRepository<Booking>, IBookingRepository
    {
        public BookingRepository():base(new Data.AppDbContext())
        {
            
        }
    }
}
