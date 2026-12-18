using Domain.Models;
using Domain.Enums;
using Service.Services;
using Service.Services.IServices;
using Service.Helpers.Constants;
using Service.Helpers.Exceptions;
using Service.Helpers.Extensions;
using Service.Helpers.Validations;
using System.Globalization;

namespace TourBooking.Controller
{
    public class BookingController
    {
        private readonly IBookingService _bookingService;
        private readonly ITourService _tourService;

        public BookingController()
        {
            _bookingService = new BookingService();
            _tourService = new TourService();
        }

        private void ShowBookingInfo(Booking booking)
        {
            $"ID: {booking.Id}".WriteInfo();
            $"Tour ID: {booking.TourId}".WriteInfo();
            $"Tour name: {booking.Tour.Name}".WriteInfo();
            $"Destination: {booking.Tour.Destination}".WriteInfo();
            $"Customer name: {booking.CustomerName}".WriteInfo();
            $"Seat count: {booking.SeatCount}".WriteInfo();

            $"{Messages.TotalPrice} {booking.TotalPrice:F2} {Messages.Currency}"
                .WriteInfo();

            if (booking.Status == BookingStatus.Active)
            {
                $"Status: {booking.Status}".WriteSuccess();
            }
            else
            {
                $"Status: {booking.Status}".WriteWarning();
            }

            $"Created at: {booking.CreatedAt:dd.MM.yyyy HH:mm}"
                .WriteInfo();

            if (booking.UpdatedAt.HasValue)
            {
                $"Updated at: {booking.UpdatedAt.Value:dd.MM.yyyy HH:mm}"
                    .WriteInfo();
            }

            Console.WriteLine("----------------------------------------");
        }

        // Methods

        public void CreateBooking()
        {
            try
            {
                var tours = _tourService.GetAll()
                    .Where(t => t.StartDate > DateTime.Now &&
                                _tourService.GetAvailableSeats(t.Id) > 0)
                    .ToList();

                if (!tours.Any())
                    throw new NotFoundException(Messages.NoAvailableTours);

                Messages.TourListTitle.WriteTitle();

                foreach (var tour in tours)
                {
                    int availableSeats =
                        _tourService.GetAvailableSeats(tour.Id);

                    $"ID: {tour.Id}".WriteInfo();
                    $"Name: {tour.Name}".WriteInfo();
                    $"Destination: {tour.Destination}".WriteInfo();
                    $"Price: {tour.Price:F2} {Messages.Currency}".WriteInfo();
                    $"Start date: {tour.StartDate:dd.MM.yyyy HH:mm}".WriteInfo();
                    $"{Messages.AvailableSeats} {availableSeats}".WriteSuccess();

                    Console.WriteLine("----------------------------------------");
                }

                Messages.EnterTourId.WriteInput();
                string? tourIdInput = Console.ReadLine();

                if (!ValidationHelper.IsValidPositiveInteger(tourIdInput))
                    throw new ValidationException(Messages.InvalidId);

                int tourId = int.Parse(tourIdInput!.Trim());

                var selectedTour = _tourService.GetById(tourId);

                if (selectedTour.StartDate <= DateTime.Now)
                    throw new OperationNotAllowedException(
                        Messages.TourAlreadyStarted);

                if (_tourService.GetAvailableSeats(tourId) <= 0)
                    throw new InsufficientSeatsException(
                        Messages.InsufficientSeats);

                Messages.EnterCustomerName.WriteInput();
                string? customerName = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(customerName))
                    throw new ValidationException(Messages.EmptyCustomerName);

                if (!ValidationHelper.IsValidFullName(customerName))
                    throw new ValidationException(Messages.InvalidCustomerName);

                Messages.EnterSeatCount.WriteInput();
                string? seatCountInput = Console.ReadLine();

                if (!ValidationHelper.IsValidPositiveInteger(seatCountInput))
                    throw new ValidationException(Messages.InvalidSeatCount);

                int seatCount = int.Parse(seatCountInput!.Trim());

                Booking booking = new Booking
                {
                    TourId = tourId,
                    CustomerName = customerName,
                    SeatCount = seatCount
                };

                _bookingService.Create(booking);

                Messages.BookingCreated.WriteSuccess();

                $"{Messages.TotalPrice} {booking.TotalPrice:F2} {Messages.Currency}"
                    .WriteSuccess();
            }
            catch (ValidationException ex)
            {
                ex.Message.WriteError();
            }
            catch (NotFoundException ex)
            {
                ex.Message.WriteWarning();
            }
            catch (InsufficientSeatsException ex)
            {
                ex.Message.WriteError();
            }
            catch (OperationNotAllowedException ex)
            {
                ex.Message.WriteError();
            }
            catch (Exception)
            {
                Messages.UnexpectedError.WriteError();
            }
        }

        public void GetAllBookings()
        {
            try
            {
                var bookings = _bookingService.GetAll();

                Messages.BookingListTitle.WriteTitle();

                foreach (var booking in bookings)
                {
                    ShowBookingInfo(booking);
                }
            }
            catch (NotFoundException ex)
            {
                ex.Message.WriteWarning();
            }
            catch (Exception)
            {
                Messages.UnexpectedError.WriteError();
            }
        }


        public void GetBookingById()
        {
            try
            {
                Messages.EnterBookingId.WriteInput();
                string? idInput = Console.ReadLine();

                if (!ValidationHelper.IsValidPositiveInteger(idInput))
                    throw new ValidationException(Messages.InvalidId);

                int id = int.Parse(idInput!.Trim());

                var booking = _bookingService.GetById(id);

                ShowBookingInfo(booking);
            }
            catch (ValidationException ex)
            {
                ex.Message.WriteError();
            }
            catch (NotFoundException ex)
            {
                ex.Message.WriteWarning();
            }
            catch (Exception)
            {
                Messages.UnexpectedError.WriteError();
            }
        }

        public void UpdateBooking()
        {
            try
            {
                Messages.EnterBookingId.WriteInput();
                string? idInput = Console.ReadLine();

                if (!ValidationHelper.IsValidPositiveInteger(idInput))
                    throw new ValidationException(Messages.InvalidId);

                int id = int.Parse(idInput!.Trim());

                var booking = _bookingService.GetById(id);

                if (booking.Status == BookingStatus.Cancelled)
                    throw new OperationNotAllowedException(
                        Messages.CancelledBookingCannotBeUpdated);

                ShowBookingInfo(booking);

                Messages.KeepCurrentValue.WriteWarning();

                Messages.EnterCustomerName.WriteInput();
                string? customerName = Console.ReadLine();

                Messages.EnterSeatCount.WriteInput();
                string? seatCountInput = Console.ReadLine();

                int? seatCount = null;

                if (!string.IsNullOrWhiteSpace(seatCountInput))
                {
                    if (!ValidationHelper.IsValidPositiveInteger(seatCountInput))
                        throw new ValidationException(Messages.InvalidSeatCount);

                    seatCount = int.Parse(seatCountInput.Trim());
                }

                _bookingService.Update(id, customerName, seatCount);

                Messages.BookingUpdated.WriteSuccess();

                var updatedBooking = _bookingService.GetById(id);

                ShowBookingInfo(updatedBooking);
            }
            catch (ValidationException ex)
            {
                ex.Message.WriteError();
            }
            catch (NotFoundException ex)
            {
                ex.Message.WriteWarning();
            }
            catch (InsufficientSeatsException ex)
            {
                ex.Message.WriteError();
            }
            catch (OperationNotAllowedException ex)
            {
                ex.Message.WriteError();
            }
            catch (Exception)
            {
                Messages.UnexpectedError.WriteError();
            }
        }

        public void DeleteBooking()
        {
            try
            {
                Messages.EnterBookingId.WriteInput();
                string? idInput = Console.ReadLine();

                if (!ValidationHelper.IsValidPositiveInteger(idInput))
                    throw new ValidationException(Messages.InvalidId);

                int id = int.Parse(idInput!.Trim());

                var booking = _bookingService.GetById(id);

                ShowBookingInfo(booking);

                Messages.ConfirmBookingDelete.WriteWarning();

                string? confirmation =
                    Console.ReadLine()?.Trim().ToUpper();

                while (confirmation != "Y" && confirmation != "N")
                {
                    if (confirmation == null)
                        return;

                    Messages.InvalidConfirmation.WriteError();

                    confirmation =
                        Console.ReadLine()?.Trim().ToUpper();
                }

                if (confirmation == "N")
                {
                    Messages.OperationCancelled.WriteWarning();
                    return;
                }

                _bookingService.Delete(id);

                Messages.BookingDeleted.WriteSuccess();
            }
            catch (ValidationException ex)
            {
                ex.Message.WriteError();
            }
            catch (NotFoundException ex)
            {
                ex.Message.WriteWarning();
            }
            catch (Exception)
            {
                Messages.UnexpectedError.WriteError();
            }
        }

        public void GetBookingsByTour()
        {
            try
            {
                Messages.EnterTourId.WriteInput();
                string? idInput = Console.ReadLine();

                if (!ValidationHelper.IsValidPositiveInteger(idInput))
                    throw new ValidationException(Messages.InvalidId);

                int tourId = int.Parse(idInput!.Trim());

                var bookings = _bookingService.GetBookingsByTour(tourId);

                Messages.BookingListTitle.WriteTitle();

                foreach (var booking in bookings)
                {
                    ShowBookingInfo(booking);
                }
            }
            catch (ValidationException ex)
            {
                ex.Message.WriteError();
            }
            catch (NotFoundException ex)
            {
                ex.Message.WriteWarning();
            }
            catch (Exception)
            {
                Messages.UnexpectedError.WriteError();
            }
        }

        public void SearchBookings()
        {
            try
            {
                Messages.EnterCustomerKeyword.WriteInput();
                string? customerName = Console.ReadLine();

                var bookings = _bookingService.SearchBookings(customerName);

                Messages.BookingListTitle.WriteTitle();

                foreach (var booking in bookings)
                {
                    ShowBookingInfo(booking);
                }
            }
            catch (NotFoundException ex)
            {
                ex.Message.WriteWarning();
            }
            catch (Exception)
            {
                Messages.UnexpectedError.WriteError();
            }
        }

        public void FilterBookings()
        {
            try
            {
                Messages.EnterBookingStatus.WriteInput();
                string? statusInput = Console.ReadLine()?.Trim().ToLower();

                BookingStatus? status = null;

                if (!string.IsNullOrWhiteSpace(statusInput))
                {
                    switch (statusInput)
                    {
                        case "1":
                        case "active":
                            status = BookingStatus.Active;
                            break;

                        case "2":
                        case "cancelled":
                            status = BookingStatus.Cancelled;
                            break;

                        default:
                            throw new ValidationException(
                                Messages.InvalidBookingStatus);
                    }
                }

                Messages.EnterStartDate.WriteInput();
                string? startDateInput = Console.ReadLine();

                DateTime? startDate = null;

                if (!string.IsNullOrWhiteSpace(startDateInput))
                {
                    if (!DateTime.TryParseExact(
                        startDateInput.Trim(),
                        ValidationConstants.DateFormat,
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out DateTime parsedStartDate))
                        throw new ValidationException(Messages.InvalidDateFormat);

                    startDate = parsedStartDate;
                }

                Messages.EnterEndDate.WriteInput();
                string? endDateInput = Console.ReadLine();

                DateTime? endDate = null;

                if (!string.IsNullOrWhiteSpace(endDateInput))
                {
                    if (!DateTime.TryParseExact(
                        endDateInput.Trim(),
                        ValidationConstants.DateFormat,
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out DateTime parsedEndDate))
                        throw new ValidationException(Messages.InvalidDateFormat);

                    endDate = parsedEndDate;
                }

                Messages.EnterSortDirection.WriteInput();
                string? sortDirection = Console.ReadLine();

                var bookings = _bookingService.FilterBookings(
                    status,
                    startDate,
                    endDate,
                    sortDirection);

                Messages.BookingListTitle.WriteTitle();

                foreach (var booking in bookings)
                {
                    ShowBookingInfo(booking);
                }
            }
            catch (ValidationException ex)
            {
                ex.Message.WriteError();
            }
            catch (NotFoundException ex)
            {
                ex.Message.WriteWarning();
            }
            catch (Exception)
            {
                Messages.UnexpectedError.WriteError();
            }
        }

        public void CancelBooking()
        {
            try
            {
                Messages.EnterBookingId.WriteInput();
                string? idInput = Console.ReadLine();

                if (!ValidationHelper.IsValidPositiveInteger(idInput))
                    throw new ValidationException(Messages.InvalidId);

                int id = int.Parse(idInput!.Trim());

                var booking = _bookingService.GetById(id);

                if (booking.Status == BookingStatus.Cancelled)
                    throw new OperationNotAllowedException(
                        Messages.BookingAlreadyCancelled);

                ShowBookingInfo(booking);

                Messages.ConfirmBookingCancel.WriteWarning();

                string? confirmation =
                    Console.ReadLine()?.Trim().ToUpper();

                while (confirmation != "Y" && confirmation != "N")
                {
                    if (confirmation == null)
                        return;

                    Messages.InvalidConfirmation.WriteError();

                    confirmation =
                        Console.ReadLine()?.Trim().ToUpper();
                }

                if (confirmation == "N")
                {
                    Messages.OperationCancelled.WriteWarning();
                    return;
                }

                _bookingService.CancelBooking(id);

                Messages.BookingCancelled.WriteSuccess();
            }
            catch (ValidationException ex)
            {
                ex.Message.WriteError();
            }
            catch (NotFoundException ex)
            {
                ex.Message.WriteWarning();
            }
            catch (OperationNotAllowedException ex)
            {
                ex.Message.WriteError();
            }
            catch (Exception)
            {
                Messages.UnexpectedError.WriteError();
            }
        }

        
    }
}