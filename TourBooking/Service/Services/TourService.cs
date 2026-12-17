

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
            _tourRepository.Add(tour);
        }

        public void Delete(int? id)
        {
            throw new NotImplementedException();
        }

        public List<Tour> FilterTours(string? name, decimal? minPrice, decimal? maxPrice, string? sortBy, string? sortDirection)
        {
            throw new NotImplementedException();
        }

        public List<Tour> GetAll() 
        {
            return _tourRepository.GetAll();
        }

        public int GetAvailableSeats(int? tourId)
        {
            throw new NotImplementedException();
        }

        public Tour GetById(int? id)
        {
            throw new NotImplementedException();
        }

        public List<Tour> GetMostBookedTours(int? topCount)
        {
            throw new NotImplementedException();
        }

        public List<Tour> SearchTours(string? keyword)
        {
            throw new NotImplementedException();
        }

        public void Update(int? id, Tour tour)
        {
            throw new NotImplementedException();
        }
    }
}
