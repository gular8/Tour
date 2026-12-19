using Domain.Models;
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
    public class TourController
    {
        private readonly ITourService _tourService;

        public TourController()
        {
            _tourService = new TourService();
        }


        // ================= SHOW TOUR INFO =================

        private void ShowTourInfo(Tour tour)
        {
            int availableSeats =
                _tourService.GetAvailableSeats(tour.Id);

            $"ID: {tour.Id}".WriteInfo();
            $"Name: {tour.Name}".WriteInfo();
            $"Destination: {tour.Destination}".WriteInfo();
            $"Price: {tour.Price:F2} {Messages.Currency}".WriteInfo();
            $"Capacity: {tour.Capacity}".WriteInfo();
            $"Available seats: {availableSeats}".WriteInfo();

            $"Start date: {tour.StartDate:dd.MM.yyyy HH:mm}".WriteInfo();
            $"Created at: {tour.CreatedAt:dd.MM.yyyy HH:mm}".WriteInfo();

            if (tour.UpdatedAt.HasValue)
            {
                $"Updated at: {tour.UpdatedAt.Value:dd.MM.yyyy HH:mm}"
                    .WriteInfo();
            }

            Console.WriteLine("----------------------------------------");
        }


        // ================= CREATE TOUR =================

        public void CreateTour()
        {
            try
            {
                string name = InputHelper.ReadValidatedString(
                    Messages.EnterTourName,
                    ValidationHelper.ValidateTourName);

                string destination = InputHelper.ReadValidatedString(
                    Messages.EnterDestination,
                    ValidationHelper.ValidateDestination);

                decimal price;

                while (true)
                {
                    price = InputHelper.ReadDecimal(
                        Messages.EnterTourPrice,
                        Messages.InvalidDecimalFormat);

                    if (price == 0)
                    {
                        Messages.ZeroNotAllowed.WriteError();
                        continue;
                    }

                    if (price < ValidationConstants.MinTourPrice)
                    {
                        Messages.InvalidTourPrice.WriteError();
                        continue;
                    }

                    break;
                }

                int capacity = InputHelper.ReadPositiveInteger(
                    Messages.EnterCapacity,
                    Messages.InvalidCapacity);

                while (true)
                {
                    DateTime startDate = InputHelper.ReadDate(
                        Messages.EnterTourStartDate,
                        ValidationConstants.TourStartDateFormat);

                    if (startDate <= DateTime.Now)
                    {
                        Messages.InvalidTourStartDate.WriteError();
                        continue;
                    }

                    Tour tour = new Tour
                    {
                        Name = name,
                        Destination = destination,
                        Price = price,
                        Capacity = capacity,
                        StartDate = startDate
                    };

                    try
                    {
                        _tourService.Create(tour);

                        Messages.TourCreated.WriteSuccess();

                        return;
                    }
                    catch (AlreadyExistsException ex)
                    {
                        ex.Message.WriteError();

                        if (!InputHelper.ReadConfirmation(
                            Messages.ConfirmRetry))
                        {
                            Messages.OperationCancelled.WriteWarning();
                            return;
                        }

                        "Please select another start date.".WriteWarning();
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


        // ================= GET ALL TOURS =================

        public void GetAllTours()
        {
            try
            {
                var tours = _tourService.GetAll();

                Messages.TourListTitle.WriteTitle();

                foreach (var tour in tours)
                {
                    ShowTourInfo(tour);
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


        // ================= GET TOUR BY ID =================

        public void GetTourById()
        {
            try
            {
                while (true)
                {
                    int id = InputHelper.ReadPositiveInteger(
                        Messages.EnterTourId,
                        Messages.InvalidId);

                    try
                    {
                        var tour = _tourService.GetById(id);

                        ShowTourInfo(tour);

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


        // ================= DELETE TOUR =================

        public void DeleteTour()
        {
            try
            {
                while (true)
                {
                    int id = InputHelper.ReadPositiveInteger(
                        Messages.EnterTourId,
                        Messages.InvalidId);

                    try
                    {
                        var tour = _tourService.GetById(id);

                        ShowTourInfo(tour);

                        bool confirmation =
                            InputHelper.ReadConfirmation(
                                Messages.ConfirmTourDelete);

                        if (!confirmation)
                        {
                            Messages.OperationCancelled.WriteWarning();
                            return;
                        }

                        _tourService.Delete(id);

                        Messages.TourDeleted.WriteSuccess();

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


        // ================= UPDATE TOUR =================

        public void UpdateTour()
        {
            try
            {
                Tour existingTour;

                while (true)
                {
                    int id = InputHelper.ReadPositiveInteger(
                        Messages.EnterTourId,
                        Messages.InvalidId);

                    try
                    {
                        existingTour = _tourService.GetById(id);
                        break;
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

                ShowTourInfo(existingTour);

                Messages.KeepCurrentValue.WriteInfo();


                // Name

                string name = InputHelper.ReadOptionalString(
                    Messages.EnterTourName,
                    ValidationHelper.ValidateTourName)
                    ?? existingTour.Name;


                // Destination

                string destination = InputHelper.ReadOptionalString(
                    Messages.EnterDestination,
                    ValidationHelper.ValidateDestination)
                    ?? existingTour.Destination;


                // Price

                decimal price = existingTour.Price;

                while (true)
                {
                    decimal? newPrice =
                        InputHelper.ReadOptionalDecimal(
                            Messages.EnterTourPrice);

                    if (!newPrice.HasValue)
                        break;

                    if (newPrice.Value == 0)
                    {
                        Messages.ZeroNotAllowed.WriteError();
                        continue;
                    }

                    if (newPrice.Value < ValidationConstants.MinTourPrice)
                    {
                        Messages.InvalidTourPrice.WriteError();
                        continue;
                    }

                    price = newPrice.Value;

                    break;
                }


                // Capacity

                int capacity = existingTour.Capacity;

                int bookedSeats = existingTour.Capacity -
                    _tourService.GetAvailableSeats(existingTour.Id);

                while (true)
                {
                    int? newCapacity =
                        InputHelper.ReadOptionalPositiveInteger(
                            Messages.EnterCapacity);

                    if (!newCapacity.HasValue)
                        break;

                    if (newCapacity.Value < bookedSeats)
                    {
                        Messages.CapacityBelowBookedSeats.WriteError();

                        $"Currently booked seats: {bookedSeats}"
                            .WriteWarning();

                        continue;
                    }

                    capacity = newCapacity.Value;

                    break;
                }


                // StartDate

                while (true)
                {
                    DateTime? newStartDate =
                        InputHelper.ReadOptionalDate(
                            Messages.EnterTourStartDate,
                            ValidationConstants.TourStartDateFormat);

                    DateTime startDate =
                        newStartDate ?? existingTour.StartDate;

                    if (startDate != existingTour.StartDate &&
                        startDate <= DateTime.Now)
                    {
                        Messages.InvalidTourStartDate.WriteError();
                        continue;
                    }

                    Tour updatedTour = new Tour
                    {
                        Name = name,
                        Destination = destination,
                        Price = price,
                        Capacity = capacity,
                        StartDate = startDate
                    };

                    try
                    {
                        _tourService.Update(
                            existingTour.Id,
                            updatedTour);

                        Messages.TourUpdated.WriteSuccess();

                        return;
                    }
                    catch (AlreadyExistsException ex)
                    {
                        ex.Message.WriteError();

                        if (!InputHelper.ReadConfirmation(
                            Messages.ConfirmRetry))
                        {
                            Messages.OperationCancelled.WriteWarning();
                            return;
                        }

                        "Please select another start date.".WriteWarning();
                    }
                }
            }
            catch (OperationCanceledException)
            {
                Messages.OperationCancelled.WriteWarning();
            }
            catch (NotFoundException ex)
            {
                ex.Message.WriteWarning();
            }
            catch (ValidationException ex)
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


        // ================= SEARCH TOURS =================

        public void SearchTours()
        {
            try
            {
                while (true)
                {
                    Messages.EnterTourKeyword.WriteInput();

                    string? keyword = Console.ReadLine();

                    if (keyword == null)
                        throw new OperationCanceledException();

                    try
                    {
                        var tours =
                            _tourService.SearchTours(keyword);

                        Messages.TourListTitle.WriteTitle();

                        foreach (var tour in tours)
                        {
                            ShowTourInfo(tour);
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


        // ================= FILTER TOURS =================

        public void FilterTours()
        {
            try
            {
                Messages.EnterFilterTourName.WriteInput();

                string? name = Console.ReadLine();

                if (name == null)
                    throw new OperationCanceledException();

                name = name.Trim();


                // Minimum price

                decimal? minPrice =
                    InputHelper.ReadOptionalDecimal(
                        Messages.EnterMinPrice);


                // Maximum price

                decimal? maxPrice;

                while (true)
                {
                    maxPrice = InputHelper.ReadOptionalDecimal(
                        Messages.EnterMaxPrice);

                    if (!maxPrice.HasValue)
                        break;

                    if (minPrice.HasValue &&
                        maxPrice.Value < minPrice.Value)
                    {
                        Messages.InvalidPriceRange.WriteError();
                        continue;
                    }

                    break;
                }


                // Sort property

                string sortBy;

                while (true)
                {
                    Messages.EnterSortBy.WriteInput();

                    "1. Name".WriteInfo();
                    "2. Destination".WriteInfo();
                    "3. Price".WriteInfo();
                    "4. Capacity".WriteInfo();
                    "5. StartDate".WriteInfo();
                    "6. CreatedAt".WriteInfo();

                    string? input = Console.ReadLine();

                    if (input == null)
                        throw new OperationCanceledException();

                    input = input.Trim().ToLowerInvariant();

                    switch (input)
                    {
                        case "1":
                        case "name":
                            sortBy = "name";
                            break;

                        case "2":
                        case "destination":
                            sortBy = "destination";
                            break;

                        case "3":
                        case "price":
                            sortBy = "price";
                            break;

                        case "4":
                        case "capacity":
                            sortBy = "capacity";
                            break;

                        case "5":
                        case "startdate":
                            sortBy = "startdate";
                            break;

                        case "":
                        case "6":
                        case "createdat":
                            sortBy = "createdat";
                            break;

                        default:
                            Messages.InvalidSortBy.WriteError();
                            continue;
                    }

                    break;
                }


                // Sort direction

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


                var tours = _tourService.FilterTours(
                    name,
                    minPrice,
                    maxPrice,
                    sortBy,
                    sortDirection);

                Messages.TourListTitle.WriteTitle();

                foreach (var tour in tours)
                {
                    ShowTourInfo(tour);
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


        // ================= GET AVAILABLE SEATS =================

        public void GetAvailableSeats()
        {
            try
            {
                while (true)
                {
                    int id = InputHelper.ReadPositiveInteger(
                        Messages.EnterTourId,
                        Messages.InvalidId);

                    try
                    {
                        var tour = _tourService.GetById(id);

                        int availableSeats =
                            _tourService.GetAvailableSeats(id);

                        SeatMapHelper.ShowSeatMap(
                            tour.Name,
                            tour.Capacity,
                            availableSeats);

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


        // ================= GET MOST BOOKED TOURS =================

        public void GetMostBookedTours()
        {
            try
            {
                int topCount = InputHelper.ReadPositiveInteger(Messages.EnterTopCount,Messages.InvalidTopCount);

                var tours =
                    _tourService.GetMostBookedTours(topCount);

                Messages.MostBookedToursTitle.WriteTitle();

                int rank = 1;

                foreach (var tour in tours)
                {
                    int availableSeats =
                        _tourService.GetAvailableSeats(tour.Id);

                    int bookedSeats =
                        tour.Capacity - availableSeats;

                    $"Rank: {rank}".WriteTitle();

                    $"ID: {tour.Id}".WriteInfo();

                    $"Name: {tour.Name}".WriteInfo();

                    $"Destination: {tour.Destination}".WriteInfo();

                    $"Price: {tour.Price:F2} {Messages.Currency}"
                        .WriteInfo();

                    $"Capacity: {tour.Capacity}".WriteInfo();

                    $"{Messages.BookedSeats} {bookedSeats}"
                        .WriteSuccess();

                    $"{Messages.AvailableSeats} {availableSeats}"
                        .WriteInfo();

                    "----------------------------------------".WriteInfo();

                    rank++;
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
    }
}