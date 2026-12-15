

using Domain.Models;
using Repository.Repositories;
using Repository.Repositories.IRepositories;
using Service.Services.IServices;

namespace Service.Services
{
    public class TourService : ITourService
    {
        private readonly ITourRepository _tourRepository;
        public TourService()
        {
            _tourRepository = new TourRepository();
        }
        public void Create(Tour tour)
        {
            throw new NotImplementedException();
        }
    }
}
