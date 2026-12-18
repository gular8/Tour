using Domain.Models;
using Domain.Enums;
using Repository.Repositories;
using Repository.Repositories.IRepositories;
using Service.Services.IServices;
using Service.Helpers.Constants;
using Service.Helpers.Exceptions;
using Service.Helpers.Validations;

namespace Service.Services
{
    public class BookingService : IBookingService
    {
        private readonly IBookingRepository _bookingRepository;
        private readonly ITourRepository _tourRepository;

        public BookingService()
        {
            _bookingRepository = new BookingRepository();
            _tourRepository = new TourRepository();
        }

        public void Create(Booking booking)
        {
            if (booking == null)
                throw new ValidationException(Messages.NullBooking);

            if (string.IsNullOrWhiteSpace(booking.CustomerName))
                throw new ValidationException(Messages.EmptyCustomerName);

            if (!ValidationHelper.IsValidFullName(booking.CustomerName))
                throw new ValidationException(Messages.InvalidCustomerName);

            if (booking.SeatCount < ValidationConstants.MinSeatCount)
                throw new ValidationException(Messages.InvalidSeatCount);

            if (!ValidationHelper.IsValidId(booking.TourId))
                throw new ValidationException(Messages.InvalidId);

            var tour = _tourRepository.GetById(booking.TourId);

            if (tour == null)
                throw new NotFoundException(Messages.TourNotFound);

            if (tour.StartDate <= DateTime.Now)
                throw new OperationNotAllowedException(
                    Messages.TourAlreadyStarted);

            int bookedSeats = _bookingRepository.GetAll()
                .Where(b => b.TourId == tour.Id &&
                            b.Status == BookingStatus.Active)
                .Sum(b => b.SeatCount);

            int availableSeats = tour.Capacity - bookedSeats;

            if (booking.SeatCount > availableSeats)
                throw new InsufficientSeatsException(
                    Messages.InsufficientSeats);

            booking.CustomerName = booking.CustomerName.Trim();

            booking.TotalPrice = Math.Round(
                booking.SeatCount * tour.Price,
                ValidationConstants.PriceDecimalPlaces,
                MidpointRounding.AwayFromZero);

            booking.Status = BookingStatus.Active;

            _bookingRepository.Add(booking);
        }

        public List<Booking> GetAll()
        {
            var bookings = _bookingRepository.GetAll("Tour")
                .Where(b => b.Status == BookingStatus.Active)
                .OrderByDescending(b => b.CreatedAt)
                .ThenByDescending(b => b.Id)
                .ToList();

            if (!bookings.Any())
                throw new NotFoundException(
                    Messages.EmptyActiveBookingList);

            return bookings;
        }

        public Booking GetById(int? id)
        {
            if (!ValidationHelper.IsValidId(id))
                throw new ValidationException(Messages.InvalidId);

            var booking = _bookingRepository.GetById(
                id.GetValueOrDefault(), "Tour");

            if (booking == null)
                throw new NotFoundException(Messages.BookingNotFound);

            return booking;
        }

        public void Update(
            int? id,
            string? customerName,
            int? seatCount)
        {
            var booking = GetById(id);

            if (booking.Status == BookingStatus.Cancelled)
                throw new OperationNotAllowedException(
                    Messages.CancelledBookingCannotBeUpdated);

            var tour = _tourRepository.GetById(booking.TourId);

            if (tour == null)
                throw new NotFoundException(Messages.TourNotFound);

            if (tour.StartDate <= DateTime.Now)
                throw new OperationNotAllowedException(
                    Messages.TourAlreadyStarted);

            string newCustomerName =
                string.IsNullOrWhiteSpace(customerName)
                ? booking.CustomerName
                : customerName.Trim();

            int newSeatCount = seatCount ?? booking.SeatCount;

            if (!ValidationHelper.IsValidFullName(newCustomerName))
                throw new ValidationException(
                    Messages.InvalidCustomerName);

            if (newSeatCount < ValidationConstants.MinSeatCount)
                throw new ValidationException(Messages.InvalidSeatCount);

            int oldSeatCount = booking.SeatCount;

            decimal newTotalPrice = booking.TotalPrice;

            int seatDifference = newSeatCount - oldSeatCount;

            if (seatDifference > 0)
            {
                int bookedSeats = _bookingRepository.GetAll()
                    .Where(b => b.TourId == tour.Id &&
                                b.Status == BookingStatus.Active)
                    .Sum(b => b.SeatCount);

                int availableSeats = tour.Capacity - bookedSeats;

                if (seatDifference > availableSeats)
                    throw new InsufficientSeatsException(
                        Messages.InsufficientSeats);

                newTotalPrice += seatDifference * tour.Price;
            }
            else if (seatDifference < 0)
            {
                decimal averagePrice =
                    booking.TotalPrice / oldSeatCount;

                newTotalPrice = averagePrice * newSeatCount;
            }

            newTotalPrice = Math.Round(
                newTotalPrice,
                ValidationConstants.PriceDecimalPlaces,
                MidpointRounding.AwayFromZero);

            booking.CustomerName = newCustomerName;
            booking.SeatCount = newSeatCount;
            booking.TotalPrice = newTotalPrice;
            booking.UpdatedAt = DateTime.Now;

            _bookingRepository.Update(booking);
        }

        public void Delete(int? id)
        {
            var booking = GetById(id);

            _bookingRepository.Delete(booking);
        }

        public List<Booking> GetBookingsByTour(int? tourId)
        {
            if (!ValidationHelper.IsValidId(tourId))
                throw new ValidationException(Messages.InvalidId);

            var tour = _tourRepository.GetById(
                tourId.GetValueOrDefault());

            if (tour == null)
                throw new NotFoundException(Messages.TourNotFound);

            var bookings = _bookingRepository.GetAll("Tour")
                .Where(b => b.TourId == tour.Id)
                .OrderByDescending(b => b.CreatedAt)
                .ThenByDescending(b => b.Id)
                .ToList();

            if (!bookings.Any())
                throw new NotFoundException(Messages.NoBookingsForTour);

            return bookings;
        }

        public List<Booking> SearchBookings(string? customerName)
        {
            var bookings = _bookingRepository.GetAll("Tour")
                .AsEnumerable();

            if (!string.IsNullOrWhiteSpace(customerName))
            {
                customerName = customerName.Trim().ToLower();

                bookings = bookings.Where(b =>
                    b.CustomerName.ToLower().Contains(customerName));
            }

            var result = bookings
                .OrderByDescending(b => b.CreatedAt)
                .ThenByDescending(b => b.Id)
                .ToList();

            if (!result.Any())
                throw new NotFoundException(Messages.NoMatchingBookings);

            return result;
        }

        public List<Booking> FilterBookings(
            BookingStatus? status,
            DateTime? startDate,
            DateTime? endDate,
            string? sortDirection)
        {
            if (status.HasValue &&
                !Enum.IsDefined(typeof(BookingStatus), status.Value))
                throw new ValidationException(
                    Messages.InvalidBookingStatus);

            if (startDate.HasValue && endDate.HasValue &&
                startDate.Value.Date > endDate.Value.Date)
                throw new ValidationException(Messages.InvalidDateRange);

            sortDirection = sortDirection?.Trim().ToUpper();

            if (string.IsNullOrWhiteSpace(sortDirection))
                sortDirection = ValidationConstants.Descending;

            if (sortDirection == "1")
                sortDirection = ValidationConstants.Ascending;

            if (sortDirection == "2")
                sortDirection = ValidationConstants.Descending;

            if (sortDirection != ValidationConstants.Ascending &&
                sortDirection != ValidationConstants.Descending)
                throw new ValidationException(
                    Messages.InvalidSortDirection);

            var bookings = _bookingRepository.GetAll("Tour")
                .AsEnumerable();

            if (status.HasValue)
            {
                bookings = bookings.Where(b =>
                    b.Status == status.Value);
            }

            if (startDate.HasValue)
            {
                bookings = bookings.Where(b =>
                    b.CreatedAt.Date >= startDate.Value.Date);
            }

            if (endDate.HasValue)
            {
                bookings = bookings.Where(b =>
                    b.CreatedAt.Date <= endDate.Value.Date);
            }

            bool isAscending =
                sortDirection == ValidationConstants.Ascending;

            var result = isAscending
                ? bookings.OrderBy(b => b.SeatCount)
                    .ThenByDescending(b => b.CreatedAt)
                    .ThenByDescending(b => b.Id)
                    .ToList()
                : bookings.OrderByDescending(b => b.SeatCount)
                    .ThenByDescending(b => b.CreatedAt)
                    .ThenByDescending(b => b.Id)
                    .ToList();

            if (!result.Any())
                throw new NotFoundException(Messages.NoMatchingBookings);

            return result;
        }

        public void CancelBooking(int? bookingId)
        {
            var booking = GetById(bookingId);

            if (booking.Status == BookingStatus.Cancelled)
                throw new OperationNotAllowedException(
                    Messages.BookingAlreadyCancelled);

            booking.Status = BookingStatus.Cancelled;
            booking.UpdatedAt = DateTime.Now;

            _bookingRepository.Update(booking);
        }
    }
}