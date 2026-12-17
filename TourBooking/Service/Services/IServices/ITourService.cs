

using Domain.Models;

namespace Service.Services.IServices
{
    public interface ITourService
    {

        void Create(Tour tour);

        List<Tour> GetAll();

        Tour GetById(int? id);

        void Delete(int? id);

        void Update(int? id, Tour tour);

        // Additional methods
        List<Tour> SearchTours(string? keyword);

        List<Tour> FilterTours(
            string? name,
            decimal? minPrice,
            decimal? maxPrice,
            string? sortBy,
            string? sortDirection);

        int GetAvailableSeats(int? tourId);

        List<Tour> GetMostBookedTours(int? topCount);

}
}
