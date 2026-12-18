using Domain.Models;
using Domain.Enums;
using Service.Services;
using Service.Services.IServices;
using Service.Helpers.Constants;
using Service.Helpers.Exceptions;
using Service.Helpers.Extensions;
using Service.Helpers.Validations;
using System.Globalization;
using Service.Helpers.Inputs;
using Service.Helpers.Visualizations;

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
                var availableTours = _tourService.GetAll()
                    .Where(t => t.StartDate > DateTime.Now &&
                        _tourService.GetAvailableSeats(t.Id) > 0)
                    .ToList();

                if (!availableTours.Any())
                {
                    Messages.NoAvailableTours.WriteWarning();
                    return;
                }

                Messages.TourListTitle.WriteTitle();

                foreach (var tour in availableTours)
                {
                    $"ID: {tour.Id}".WriteInfo();
                    $"Name: {tour.Name}".WriteInfo();
                    $"Destination: {tour.Destination}".WriteInfo();

                    $"Price: {tour.Price:F2} {Messages.Currency}"
                        .WriteInfo();

                    $"Start date: {tour.StartDate:dd.MM.yyyy HH:mm}"
                        .WriteInfo();

                    $"{Messages.AvailableSeats} {_tourService.GetAvailableSeats(tour.Id)}"
                        .WriteSuccess();

                    "----------------------------------------".WriteInfo();
                }

                Tour selectedTour;

                // TourId validation
                while (true)
                {
                    int tourId = InputHelper.ReadPositiveInteger(
                        Messages.EnterTourId,
                        Messages.InvalidId);

                    try
                    {
                        selectedTour = _tourService.GetById(tourId);

                        if (selectedTour.StartDate <= DateTime.Now)
                        {
                            Messages.TourAlreadyStarted.WriteError();
                            continue;
                        }

                        if (_tourService.GetAvailableSeats(tourId) <= 0)
                        {
                            Messages.InsufficientSeats.WriteError();
                            continue;
                        }

                        break;
                    }
                    catch (NotFoundException ex)
                    {
                        ex.Message.WriteWarning();

                        if (!InputHelper.ReadConfirmation(
                            Messages.ConfirmRetry))
                            return;
                    }
                }

             
                SeatMapHelper.ShowSeatMap(
                selectedTour.Name,
                selectedTour.Capacity,
                _tourService.GetAvailableSeats(selectedTour.Id));


                // CustomerName validation

                string customerName;

                while (true)
                {
                    customerName = InputHelper.ReadRequiredString(
                        Messages.EnterCustomerName,
                        Messages.EmptyCustomerName);

                    if (ValidationHelper.IsValidFullName(customerName))
                        break;

                    Messages.InvalidCustomerName.WriteError();
                }

                // SeatCount validation
                while (true)
                {
                    int seatCount = InputHelper.ReadPositiveInteger(
                        Messages.EnterSeatCount,
                        Messages.InvalidSeatCount);

                    int availableSeats =
                        _tourService.GetAvailableSeats(selectedTour.Id);

                    if (seatCount > availableSeats)
                    {
                        Messages.InsufficientSeats.WriteError();

                        $"{Messages.AvailableSeats} {availableSeats}"
                            .WriteWarning();

                        continue;
                    }

                    Booking booking = new Booking
                    {
                        TourId = selectedTour.Id,
                        CustomerName = customerName,
                        SeatCount = seatCount
                    };

                    try
                    {
                        _bookingService.Create(booking);

                        Messages.BookingCreated.WriteSuccess();

                        $"{Messages.TotalPrice} {booking.TotalPrice:F2} {Messages.Currency}"
                            .WriteSuccess();

                        return;
                    }
                    catch (InsufficientSeatsException ex)
                    {
                        ex.Message.WriteError();

                        if (_tourService.GetAvailableSeats(selectedTour.Id) <= 0)
                            return;
                    }
                }
            }
            catch (OperationCanceledException)
            {
                Messages.OperationCancelled.WriteWarning();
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
                while (true)
                {
                    int id = InputHelper.ReadPositiveInteger(
                        Messages.EnterBookingId,
                        Messages.InvalidId);

                    try
                    {
                        var booking = _bookingService.GetById(id);

                        ShowBookingInfo(booking);

                        return;
                    }
                    catch (NotFoundException ex)
                    {
                        ex.Message.WriteWarning();

                        if (!InputHelper.ReadConfirmation(
                            Messages.ConfirmRetry))
                            return;
                    }
                }
            }
            catch (OperationCanceledException)
            {
                Messages.OperationCancelled.WriteWarning();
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
                Booking existingBooking;

                // BookingId validation
                while (true)
                {
                    int id = InputHelper.ReadPositiveInteger(
                        Messages.EnterBookingId,
                        Messages.InvalidId);

                    try
                    {
                        existingBooking = _bookingService.GetById(id);

                        if (existingBooking.Status == BookingStatus.Cancelled)
                        {
                            Messages.CancelledBookingCannotBeUpdated
                                .WriteError();
                        }
                        else if (existingBooking.Tour.StartDate <= DateTime.Now)
                        {
                            Messages.TourAlreadyStarted.WriteError();
                        }
                        else
                        {
                            break;
                        }
                    }
                    catch (NotFoundException ex)
                    {
                        ex.Message.WriteWarning();
                    }

                    if (!InputHelper.ReadConfirmation(
                        Messages.ConfirmRetry))
                        return;
                }

                ShowBookingInfo(existingBooking);

                Messages.KeepCurrentValue.WriteInfo();

                string? customerName = null;

                // CustomerName validation
                while (true)
                {
                    Messages.EnterCustomerName.WriteInput();
                    string? input = Console.ReadLine();

                    if (input == null)
                        throw new OperationCanceledException();

                    if (string.IsNullOrWhiteSpace(input))
                        break;

                    if (ValidationHelper.IsValidFullName(input))
                    {
                        customerName = input.Trim();
                        break;
                    }

                    Messages.InvalidCustomerName.WriteError();
                }

                // SeatCount validation
                while (true)
                {
                    Messages.EnterSeatCount.WriteInput();
                    string? input = Console.ReadLine();

                    if (input == null)
                        throw new OperationCanceledException();

                    int? seatCount = null;

                    if (!string.IsNullOrWhiteSpace(input))
                    {
                        if (!ValidationHelper.IsValidPositiveInteger(input))
                        {
                            Messages.InvalidSeatCount.WriteError();
                            continue;
                        }

                        seatCount = int.Parse(input.Trim());

                        int availableSeats =
                            _tourService.GetAvailableSeats(
                                existingBooking.TourId);

                        int seatDifference =
                            seatCount.Value - existingBooking.SeatCount;

                        if (seatDifference > availableSeats)
                        {
                            Messages.InsufficientSeats.WriteError();

                            $"Maximum seat count: {existingBooking.SeatCount + availableSeats}".WriteWarning();

                            continue;
                        }
                    }

                    try
                    {
                        _bookingService.Update(
                            existingBooking.Id,
                            customerName,
                            seatCount);

                        Messages.BookingUpdated.WriteSuccess();

                        var updatedBooking =
                            _bookingService.GetById(existingBooking.Id);

                        ShowBookingInfo(updatedBooking);

                        return;
                    }
                    catch (InsufficientSeatsException ex)
                    {
                        ex.Message.WriteError();
                    }
                }
            }
            catch (OperationCanceledException)
            {
                Messages.OperationCancelled.WriteWarning();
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

        public void DeleteBooking()
        {
            try
            {
                while (true)
                {
                    int id = InputHelper.ReadPositiveInteger(
                        Messages.EnterBookingId,
                        Messages.InvalidId);

                    try
                    {
                        var booking = _bookingService.GetById(id);

                        ShowBookingInfo(booking);

                        bool confirmation = InputHelper.ReadConfirmation(
                            Messages.ConfirmBookingDelete);

                        if (!confirmation)
                        {
                            Messages.OperationCancelled.WriteWarning();
                            return;
                        }

                        _bookingService.Delete(id);

                        Messages.BookingDeleted.WriteSuccess();

                        return;
                    }
                    catch (NotFoundException ex)
                    {
                        ex.Message.WriteWarning();

                        if (!InputHelper.ReadConfirmation(
                            Messages.ConfirmRetry))
                            return;
                    }
                }
            }
            catch (OperationCanceledException)
            {
                Messages.OperationCancelled.WriteWarning();
            }
            catch (ValidationException ex)
            {
                ex.Message.WriteError();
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
                while (true)
                {
                    int tourId = InputHelper.ReadPositiveInteger(
                        Messages.EnterTourId,
                        Messages.InvalidId);

                    try
                    {
                        var bookings =
                            _bookingService.GetBookingsByTour(tourId);

                        Messages.BookingListTitle.WriteTitle();

                        foreach (var booking in bookings)
                        {
                            ShowBookingInfo(booking);
                        }

                        return;
                    }
                    catch (NotFoundException ex)
                    {
                        ex.Message.WriteWarning();

                        if (!InputHelper.ReadConfirmation(
                            Messages.ConfirmRetry))
                            return;
                    }
                }
            }
            catch (OperationCanceledException)
            {
                Messages.OperationCancelled.WriteWarning();
            }
            catch (ValidationException ex)
            {
                ex.Message.WriteError();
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
                while (true)
                {
                    Messages.EnterCustomerKeyword.WriteInput();
                    string? customerName = Console.ReadLine();

                    if (customerName == null)
                        throw new OperationCanceledException();

                    try
                    {
                        var bookings =
                            _bookingService.SearchBookings(customerName);

                        Messages.BookingListTitle.WriteTitle();

                        foreach (var booking in bookings)
                        {
                            ShowBookingInfo(booking);
                        }

                        return;
                    }
                    catch (NotFoundException ex)
                    {
                        ex.Message.WriteWarning();

                        if (!InputHelper.ReadConfirmation(
                            Messages.ConfirmRetry))
                            return;
                    }
                }
            }
            catch (OperationCanceledException)
            {
                Messages.OperationCancelled.WriteWarning();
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
                BookingStatus? status = null;
                DateTime? startDate = null;
                DateTime? endDate = null;
                string sortDirection;

                // Status validation
                while (true)
                {
                    Messages.EnterBookingStatus.WriteInput();
                    string? input = Console.ReadLine();

                    if (input == null)
                        throw new OperationCanceledException();

                    input = input.Trim().ToLowerInvariant();

                    if (input == "")
                        break;

                    if (input == "1" || input == "active")
                    {
                        status = BookingStatus.Active;
                        break;
                    }

                    if (input == "2" || input == "cancelled")
                    {
                        status = BookingStatus.Cancelled;
                        break;
                    }

                    Messages.InvalidBookingStatus.WriteError();
                }

                // StartDate validation
                while (true)
                {
                    Messages.EnterStartDate.WriteInput();
                    string? input = Console.ReadLine();

                    if (input == null)
                        throw new OperationCanceledException();

                    if (string.IsNullOrWhiteSpace(input))
                        break;

                    if (DateTime.TryParseExact(
                        input.Trim(),
                        ValidationConstants.DateFormat,
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out DateTime parsedDate))
                    {
                        startDate = parsedDate;
                        break;
                    }

                    Messages.InvalidDateFormat.WriteError();
                }

                // EndDate validation
                while (true)
                {
                    Messages.EnterEndDate.WriteInput();
                    string? input = Console.ReadLine();

                    if (input == null)
                        throw new OperationCanceledException();

                    if (string.IsNullOrWhiteSpace(input))
                        break;

                    if (!DateTime.TryParseExact(
                        input.Trim(),
                        ValidationConstants.DateFormat,
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out DateTime parsedDate))
                    {
                        Messages.InvalidDateFormat.WriteError();
                        continue;
                    }

                    if (startDate.HasValue &&
                        parsedDate.Date < startDate.Value.Date)
                    {
                        Messages.InvalidDateRange.WriteError();
                        continue;
                    }

                    endDate = parsedDate;
                    break;
                }

                // SortDirection validation
                while (true)
                {
                    Messages.EnterSortDirection.WriteInput();
                    string? input = Console.ReadLine();

                    if (input == null)
                        throw new OperationCanceledException();

                    input = input.Trim().ToUpperInvariant();

                    if (input == "1" || input == "ASC")
                    {
                        sortDirection = ValidationConstants.Ascending;
                        break;
                    }

                    if (input == "2" || input == "DESC" || input == "")
                    {
                        sortDirection = ValidationConstants.Descending;
                        break;
                    }

                    Messages.InvalidSortDirection.WriteError();
                }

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
            catch (OperationCanceledException)
            {
                Messages.OperationCancelled.WriteWarning();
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
                while (true)
                {
                    int id = InputHelper.ReadPositiveInteger(
                        Messages.EnterBookingId,
                        Messages.InvalidId);

                    try
                    {
                        var booking = _bookingService.GetById(id);

                        if (booking.Status == BookingStatus.Cancelled)
                            throw new OperationNotAllowedException(
                                Messages.BookingAlreadyCancelled);

                        ShowBookingInfo(booking);

                        bool confirmation = InputHelper.ReadConfirmation(
                            Messages.ConfirmBookingCancel);

                        if (!confirmation)
                        {
                            Messages.OperationCancelled.WriteWarning();
                            return;
                        }

                        _bookingService.CancelBooking(id);

                        Messages.BookingCancelled.WriteSuccess();

                        return;
                    }
                    catch (NotFoundException ex)
                    {
                        ex.Message.WriteWarning();
                    }
                    catch (OperationNotAllowedException ex)
                    {
                        ex.Message.WriteError();
                    }

                    if (!InputHelper.ReadConfirmation(
                        Messages.ConfirmRetry))
                        return;
                }
            }
            catch (OperationCanceledException)
            {
                Messages.OperationCancelled.WriteWarning();
            }
            catch (ValidationException ex)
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