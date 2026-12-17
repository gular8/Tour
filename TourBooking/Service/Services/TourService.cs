

using Domain.Enums;
using Domain.Models;
using Repository.Repositories;
using Repository.Repositories.IRepositories;
using Service.Helpers.Constants;
using Service.Helpers.Exceptions;
using Service.Helpers.Validations;
using Service.Services.IServices;

namespace Service.Services
{
    public class TourService : ITourService
    {
        private readonly ITourRepository _tourRepository;
        private readonly IBookingRepository _bookingRepository;
        public TourService()
        {
            _tourRepository = new TourRepository();
            _bookingRepository = new BookingRepository();
        }
        public void Create(Tour tour)
        {
            if (tour == null)
                throw new ValidationException(Messages.NullTour);

            if (string.IsNullOrWhiteSpace(tour.Name))
                throw new ValidationException(Messages.EmptyTourName);

            if (!ValidationHelper.IsValidTourName(tour.Name))
                throw new ValidationException(Messages.InvalidTourName);

            if (string.IsNullOrWhiteSpace(tour.Destination))
                throw new ValidationException(Messages.EmptyDestination);

            if (!ValidationHelper.IsValidDestination(tour.Destination))
                throw new ValidationException(Messages.InvalidDestination);

            if (tour.Price < ValidationConstants.MinTourPrice)
                throw new ValidationException(Messages.InvalidTourPrice);

            if (decimal.Round(tour.Price, ValidationConstants.PriceDecimalPlaces) != tour.Price)
                throw new ValidationException(Messages.InvalidPriceFormat);

            if (tour.Capacity < ValidationConstants.MinCapacity)
                throw new ValidationException(Messages.InvalidCapacity);

            if (tour.StartDate <= DateTime.Now)
                throw new ValidationException(Messages.InvalidTourStartDate);

            tour.Name = tour.Name.Trim(' ');
            tour.Destination = tour.Destination.Trim(' ');

            bool isExist = _tourRepository.GetAll().Any(t =>
                t.Name.Trim(' ').ToLower() == tour.Name.ToLower() &&
                t.Destination.Trim(' ').ToLower() == tour.Destination.ToLower() &&
                t.StartDate == tour.StartDate);

            if (isExist)
                throw new AlreadyExistsException(Messages.TourAlreadyExists);

            _tourRepository.Add(tour);
        }

        public void Delete(int? id)
        {
            var tour = GetById(id);

            bool hasBookings = _bookingRepository.GetAll().Any(b => b.TourId == tour.Id);

            if (hasBookings)
                throw new OperationNotAllowedException(Messages.TourHasBookings);

            _tourRepository.Delete(tour);
        }

        public List<Tour> FilterTours(string? name,decimal? minPrice,decimal? maxPrice,string? sortBy,string? sortDirection)
        {
            if (minPrice.HasValue && minPrice.Value < 0)
                throw new ValidationException(Messages.InvalidFilterPrice);

            if (maxPrice.HasValue && maxPrice.Value < 0)
                throw new ValidationException(Messages.InvalidFilterPrice);

            if (minPrice.HasValue &&
                decimal.Round(minPrice.Value,
                ValidationConstants.PriceDecimalPlaces) != minPrice.Value)
                throw new ValidationException(Messages.InvalidPriceFormat);

            if (maxPrice.HasValue &&
                decimal.Round(maxPrice.Value,
                ValidationConstants.PriceDecimalPlaces) != maxPrice.Value)
                throw new ValidationException(Messages.InvalidPriceFormat);

            if (minPrice.HasValue && maxPrice.HasValue &&
                minPrice.Value > maxPrice.Value)
                throw new ValidationException(Messages.InvalidPriceRange);

            sortBy = sortBy?.Trim().ToLower();
            sortDirection = sortDirection?.Trim().ToUpper();

            if (string.IsNullOrWhiteSpace(sortBy))
                sortBy = "createdat";

            if (string.IsNullOrWhiteSpace(sortDirection))
                sortDirection = ValidationConstants.Descending;

            if (sortDirection == "1")
                sortDirection = ValidationConstants.Ascending;

            if (sortDirection == "2")
                sortDirection = ValidationConstants.Descending;

            if (sortDirection != ValidationConstants.Ascending &&
                sortDirection != ValidationConstants.Descending)
                throw new ValidationException(Messages.InvalidSortDirection);

            if (sortBy != "name" &&
                sortBy != "destination" &&
                sortBy != "price" &&
                sortBy != "capacity" &&
                sortBy != "startdate" &&
                sortBy != "createdat")
                throw new ValidationException(Messages.InvalidSortBy);

            var tours = _tourRepository.GetAll().AsEnumerable();

            if (!string.IsNullOrWhiteSpace(name))
            {
                name = name.Trim().ToLower();

                tours = tours.Where(t =>
                    t.Name.ToLower().Contains(name));
            }

            if (minPrice.HasValue)
                tours = tours.Where(t => t.Price >= minPrice.Value);

            if (maxPrice.HasValue)
                tours = tours.Where(t => t.Price <= maxPrice.Value);

            bool isAscending =
                sortDirection == ValidationConstants.Ascending;

            switch (sortBy)
            {
                case "name":
                    tours = isAscending
                        ? tours.OrderBy(t => t.Name)
                        : tours.OrderByDescending(t => t.Name);
                    break;

                case "destination":
                    tours = isAscending
                        ? tours.OrderBy(t => t.Destination)
                        : tours.OrderByDescending(t => t.Destination);
                    break;

                case "price":
                    tours = isAscending
                        ? tours.OrderBy(t => t.Price)
                        : tours.OrderByDescending(t => t.Price);
                    break;

                case "capacity":
                    tours = isAscending
                        ? tours.OrderBy(t => t.Capacity)
                        : tours.OrderByDescending(t => t.Capacity);
                    break;

                case "startdate":
                    tours = isAscending
                        ? tours.OrderBy(t => t.StartDate)
                        : tours.OrderByDescending(t => t.StartDate);
                    break;

                case "createdat":
                    tours = isAscending
                        ? tours.OrderBy(t => t.CreatedAt)
                        : tours.OrderByDescending(t => t.CreatedAt);
                    break;
            }

            var result = tours.ToList();

            if (!result.Any())
                throw new NotFoundException(Messages.NoMatchingTours);

            return result;
        }

        public List<Tour> GetAll()
        {
            var tours = _tourRepository.GetAll()
                .OrderByDescending(t => t.CreatedAt)
                .ThenByDescending(t => t.Id)
                .ToList();

            if (!tours.Any())
                throw new NotFoundException(Messages.EmptyTourList);

            return tours;
        }

        public int GetAvailableSeats(int? tourId)
        {
            var tour = GetById(tourId);

            int bookedSeats = _bookingRepository.GetAll()
                .Where(b => b.TourId == tour.Id &&
                            b.Status == BookingStatus.Active)
                .Sum(b => b.SeatCount);

            int availableSeats = tour.Capacity - bookedSeats;

            return availableSeats;
        }

        public Tour GetById(int? id)
        {
            if (!ValidationHelper.IsValidId(id))
                throw new ValidationException(Messages.InvalidId);

            var tour = _tourRepository.GetById(id.Value);

            if (tour == null)
                throw new NotFoundException(Messages.TourNotFound);

            return tour;
        }

        public List<Tour> GetMostBookedTours(int? topCount)
        {
            if (!topCount.HasValue ||
                topCount.Value < ValidationConstants.MinTopCount)
                throw new ValidationException(Messages.InvalidTopCount);

            var tours = GetAll();

            var activeBookings = _bookingRepository.GetAll()
                .Where(b => b.Status == BookingStatus.Active)
                .ToList();

            var result = tours
                .Select(t => new
                {
                    Tour = t,
                    BookedSeats = activeBookings
                        .Where(b => b.TourId == t.Id)
                        .Sum(b => b.SeatCount)
                })
                .Where(t => t.BookedSeats > 0)
                .OrderByDescending(t => t.BookedSeats)
                .ThenByDescending(t => t.Tour.CreatedAt)
                .ThenByDescending(t => t.Tour.Id)
                .Take(topCount.Value)
                .Select(t => t.Tour)
                .ToList();

            if (!result.Any())
                throw new NotFoundException(Messages.NoBookedTours);

            return result;
        }

        public List<Tour> SearchTours(string? keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return GetAll();

            keyword = keyword.Trim().ToLower();

            var tours = _tourRepository.GetAll()
                .Where(t => t.Name.ToLower().Contains(keyword) ||
                            t.Destination.ToLower().Contains(keyword))
                .OrderByDescending(t => t.CreatedAt)
                .ThenByDescending(t => t.Id)
                .ToList();

            if (!tours.Any())
                throw new NotFoundException(Messages.NoMatchingTours);

            return tours;
        }

        public void Update(int? id, Tour tour)
        {
            var existTour = GetById(id);

            if (tour == null)
                throw new ValidationException(Messages.NullTour);

            if (string.IsNullOrWhiteSpace(tour.Name))
                throw new ValidationException(Messages.EmptyTourName);

            if (!ValidationHelper.IsValidTourName(tour.Name))
                throw new ValidationException(Messages.InvalidTourName);

            if (string.IsNullOrWhiteSpace(tour.Destination))
                throw new ValidationException(Messages.EmptyDestination);

            if (!ValidationHelper.IsValidDestination(tour.Destination))
                throw new ValidationException(Messages.InvalidDestination);

            if (tour.Price < ValidationConstants.MinTourPrice)
                throw new ValidationException(Messages.InvalidTourPrice);

            if (decimal.Round(tour.Price, ValidationConstants.PriceDecimalPlaces) != tour.Price)
                throw new ValidationException(Messages.InvalidPriceFormat);

            if (tour.Capacity < ValidationConstants.MinCapacity)
                throw new ValidationException(Messages.InvalidCapacity);

            if (tour.StartDate != existTour.StartDate &&
                tour.StartDate <= DateTime.Now)
                throw new ValidationException(Messages.InvalidTourStartDate);

            string name = tour.Name.Trim(' ');
            string destination = tour.Destination.Trim(' ');

            bool isExist = _tourRepository.GetAll().Any(t =>
                t.Id != existTour.Id &&
                t.Name.Trim(' ').ToLower() == name.ToLower() &&
                t.Destination.Trim(' ').ToLower() == destination.ToLower() &&
                t.StartDate == tour.StartDate);

            if (isExist)
                throw new AlreadyExistsException(Messages.TourAlreadyExists);

            int bookedSeats = _bookingRepository.GetAll()
                .Where(b => b.TourId == existTour.Id &&
                            b.Status == BookingStatus.Active)
                .Sum(b => b.SeatCount);

            if (tour.Capacity < bookedSeats)
                throw new OperationNotAllowedException(Messages.CapacityBelowBookedSeats);

            existTour.Name = name;
            existTour.Destination = destination;
            existTour.Price = tour.Price;
            existTour.Capacity = tour.Capacity;
            existTour.StartDate = tour.StartDate;
            existTour.UpdatedAt = DateTime.Now;

            _tourRepository.Update(existTour);
        }
    }
}
