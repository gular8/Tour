
using Domain.Models;
using Repository.Repositories.IRepositories;

namespace Repository.Repositories
{
    public class TourRepository : BaseRepository<Tour>, ITourRepository
    {
        public TourRepository() : base(new Data.AppDbContext())
        {
        }
    }
}
