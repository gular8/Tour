using Domain.Models;
using Domain.Enums;
using Service.Services;
using Service.Services.IServices;
using Service.Helpers.Constants;
using Service.Helpers.Exceptions;
using Service.Helpers.Extensions;
using Service.Helpers.Validations;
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


        // ================= SHOW BOOKING INFO =================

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


        // ================= CREATE BOOKING =================

        public void CreateBooking()
        {
            try
            {
                var availableTours = _tourService.GetAll()
                    .Where(t =>
                        t.StartDate > DateTime.Now &&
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
                        }
                        else if (_tourService.GetAvailableSeats(tourId) <= 0)
                        {
                            Messages.InsufficientSeats.WriteError();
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
                    {
                        return;
                    }
                }


                // Seat map

                SeatMapHelper.ShowSeatMap(
                    selectedTour.Name,
                    selectedTour.Capacity,
                    _tourService.GetAvailableSeats(selectedTour.Id));


                // CustomerName validation

                string customerName =
                    InputHelper.ReadValidatedString(
                        Messages.EnterCustomerName,
                        ValidationHelper.ValidateCustomerName);


                // SeatCount validation

                while (true)
                {
                    int availableSeats =
                        _tourService.GetAvailableSeats(
                            selectedTour.Id);

                    if (availableSeats <= 0)
                    {
                        Messages.InsufficientSeats.WriteError();
                        return;
                    }

                    int seatCount =
                        InputHelper.ReadPositiveInteger(
                            Messages.EnterSeatCount,
                            Messages.InvalidSeatCount);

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

                        int remainingSeats =
                            _tourService.GetAvailableSeats(
                                selectedTour.Id);

                        $"{Messages.AvailableSeats} {remainingSeats}"
                            .WriteWarning();

                        if (remainingSeats <= 0)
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


        // ================= GET ALL BOOKINGS =================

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


        // ================= GET BOOKING BY ID =================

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
                        var booking =
                            _bookingService.GetById(id);

                        ShowBookingInfo(booking);

                        return;
                    }
                    catch (NotFoundException ex)
                    {
                        ex.Message.WriteWarning();

                        if (!InputHelper.ReadConfirmation(
                            Messages.ConfirmRetry))
                        {
                            return;
                        }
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


        // ================= UPDATE BOOKING =================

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
                        existingBooking =
                            _bookingService.GetById(id);

                        if (existingBooking.Status ==
                            BookingStatus.Cancelled)
                        {
                            Messages.CancelledBookingCannotBeUpdated
                                .WriteError();
                        }
                        else if (existingBooking.Tour.StartDate <=
                                 DateTime.Now)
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
                    {
                        return;
                    }
                }

                ShowBookingInfo(existingBooking);

                Messages.KeepCurrentValue.WriteInfo();


                // CustomerName validation

                string? customerName =
                    InputHelper.ReadOptionalString(
                        Messages.EnterCustomerName,
                        ValidationHelper.ValidateCustomerName);


                // SeatCount validation

                while (true)
                {
                    int? seatCount =
                        InputHelper.ReadOptionalPositiveInteger(
                            Messages.EnterSeatCount);

                    if (seatCount.HasValue)
                    {
                        int availableSeats =
                            _tourService.GetAvailableSeats(
                                existingBooking.TourId);

                        int seatDifference =
                            seatCount.Value -
                            existingBooking.SeatCount;

                        if (seatDifference > availableSeats)
                        {
                            Messages.InsufficientSeats.WriteError();

                            int maximumSeatCount =
                                existingBooking.SeatCount +
                                availableSeats;

                            $"Maximum seat count: {maximumSeatCount}"
                                .WriteWarning();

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
                            _bookingService.GetById(
                                existingBooking.Id);

                        ShowBookingInfo(updatedBooking);

                        return;
                    }
                    catch (InsufficientSeatsException ex)
                    {
                        ex.Message.WriteError();

                        int availableSeats =
                            _tourService.GetAvailableSeats(
                                existingBooking.TourId);

                        int maximumSeatCount =
                            existingBooking.SeatCount +
                            availableSeats;

                        $"Maximum seat count: {maximumSeatCount}"
                            .WriteWarning();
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


        // ================= DELETE BOOKING =================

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
                        var booking =
                            _bookingService.GetById(id);

                        ShowBookingInfo(booking);

                        bool confirmation =
                            InputHelper.ReadConfirmation(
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
                        {
                            return;
                        }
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


        // ================= GET BOOKINGS BY TOUR =================

        public void GetBookingsByTour()
        {
            try
            {
                while (true)
                {
                    int tourId =
                        InputHelper.ReadPositiveInteger(
                            Messages.EnterTourId,
                            Messages.InvalidId);

                    try
                    {
                        var bookings =
                            _bookingService.GetBookingsByTour(
                                tourId);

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
                        {
                            return;
                        }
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


        // ================= SEARCH BOOKINGS =================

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
                            _bookingService.SearchBookings(
                                customerName);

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
                        {
                            return;
                        }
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


        // ================= FILTER BOOKINGS =================

        public void FilterBookings()
        {
            try
            {
                BookingStatus? status = null;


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

                DateTime? startDate =
                    InputHelper.ReadOptionalDate(
                        Messages.EnterStartDate,
                        ValidationConstants.DateFormat);


                // EndDate validation

                DateTime? endDate;

                while (true)
                {
                    endDate = InputHelper.ReadOptionalDate(
                        Messages.EnterEndDate,
                        ValidationConstants.DateFormat);

                    if (!endDate.HasValue)
                        break;

                    if (startDate.HasValue &&
                        endDate.Value.Date < startDate.Value.Date)
                    {
                        Messages.InvalidDateRange.WriteError();
                        continue;
                    }

                    break;
                }


                // SortDirection validation

                string sortDirection;

                while (true)
                {
                    Messages.EnterSortDirection.WriteInput();

                    string? input = Console.ReadLine();

                    if (input == null)
                        throw new OperationCanceledException();

                    input = input.Trim().ToUpperInvariant();

                    if (input == "1" ||
                        input == ValidationConstants.Ascending)
                    {
                        sortDirection =
                            ValidationConstants.Ascending;

                        break;
                    }

                    if (input == "2" ||
                        input == ValidationConstants.Descending ||
                        input == "")
                    {
                        sortDirection =
                            ValidationConstants.Descending;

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


        // ================= CANCEL BOOKING =================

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
                        var booking =
                            _bookingService.GetById(id);

                        if (booking.Status ==
                            BookingStatus.Cancelled)
                        {
                            throw new OperationNotAllowedException(
                                Messages.BookingAlreadyCancelled);
                        }

                        ShowBookingInfo(booking);

                        bool confirmation =
                            InputHelper.ReadConfirmation(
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
                    {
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
    }
}