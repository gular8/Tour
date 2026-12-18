using Domain.Models;
using Service.Services;
using Service.Services.IServices;
using Service.Helpers.Constants;
using Service.Helpers.Exceptions;
using Service.Helpers.Extensions;
using Service.Helpers.Validations;
using System.Globalization;
using Service.Helpers.Inputs;

namespace TourBooking.Controller
{
    public class TourController
    {
        private readonly ITourService _tourService;

        public TourController()
        {
            _tourService = new TourService();
        }

        private void ShowTourInfo(Tour tour)
        {
            int availableSeats = _tourService.GetAvailableSeats(tour.Id);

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

        // Methods

        public void CreateTour()
        {
            try
            {
                string name;
                string destination;
                decimal price;
                DateTime startDate;

                while (true)
                {
                    name = InputHelper.ReadRequiredString(
                        Messages.EnterTourName,
                        Messages.EmptyTourName);

                    if (ValidationHelper.IsValidTourName(name))
                        break;

                    Messages.InvalidTourName.WriteError();
                }

                while (true)
                {
                    destination = InputHelper.ReadRequiredString(
                        Messages.EnterDestination,
                        Messages.EmptyDestination);

                    if (ValidationHelper.IsValidDestination(destination))
                        break;

                    Messages.InvalidDestination.WriteError();
                }

                while (true)
                {
                    price = InputHelper.ReadDecimal(
                        Messages.EnterTourPrice,
                        Messages.InvalidPriceFormat);

                    if (price >= ValidationConstants.MinTourPrice)
                        break;

                    Messages.InvalidTourPrice.WriteError();
                }

                int capacity = InputHelper.ReadPositiveInteger(
                    Messages.EnterCapacity,
                    Messages.InvalidCapacity);

                while (true)
                {
                    startDate = InputHelper.ReadDate(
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
                        break;
                    }
                    catch (AlreadyExistsException ex)
                    {
                        ex.Message.WriteError();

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

                        bool confirmation = InputHelper.ReadConfirmation(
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

                    if (!InputHelper.ReadConfirmation(Messages.ConfirmRetry))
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
                            return;
                    }
                }

                ShowTourInfo(existingTour);

                Messages.KeepCurrentValue.WriteInfo();

                string name = existingTour.Name;
                string destination = existingTour.Destination;
                decimal price = existingTour.Price;
                int capacity = existingTour.Capacity;
                DateTime startDate = existingTour.StartDate;

                // Name
                while (true)
                {
                    Messages.EnterTourName.WriteInput();
                    string? input = Console.ReadLine();

                    if (input == null)
                        throw new OperationCanceledException();

                    if (string.IsNullOrWhiteSpace(input))
                        break;

                    if (ValidationHelper.IsValidTourName(input))
                    {
                        name = input.Trim();
                        break;
                    }

                    Messages.InvalidTourName.WriteError();
                }

                // Destination
                while (true)
                {
                    Messages.EnterDestination.WriteInput();
                    string? input = Console.ReadLine();

                    if (input == null)
                        throw new OperationCanceledException();

                    if (string.IsNullOrWhiteSpace(input))
                        break;

                    if (ValidationHelper.IsValidDestination(input))
                    {
                        destination = input.Trim();
                        break;
                    }

                    Messages.InvalidDestination.WriteError();
                }

                // Price
                while (true)
                {
                    Messages.EnterTourPrice.WriteInput();
                    string? input = Console.ReadLine();

                    if (input == null)
                        throw new OperationCanceledException();

                    if (string.IsNullOrWhiteSpace(input))
                        break;

                    if (!ValidationHelper.IsValidDecimal(input))
                    {
                        Messages.InvalidPriceFormat.WriteError();
                        continue;
                    }

                    decimal newPrice = decimal.Parse(
                        input.Trim().Replace(',', '.'),
                        CultureInfo.InvariantCulture);

                    if (newPrice < ValidationConstants.MinTourPrice)
                    {
                        Messages.InvalidTourPrice.WriteError();
                        continue;
                    }

                    price = newPrice;
                    break;
                }

                // Capacity
                int bookedSeats = existingTour.Capacity -
                    _tourService.GetAvailableSeats(existingTour.Id);

                while (true)
                {
                    Messages.EnterCapacity.WriteInput();
                    string? input = Console.ReadLine();

                    if (input == null)
                        throw new OperationCanceledException();

                    if (string.IsNullOrWhiteSpace(input))
                        break;

                    if (!ValidationHelper.IsValidPositiveInteger(input))
                    {
                        Messages.InvalidCapacity.WriteError();
                        continue;
                    }

                    int newCapacity = int.Parse(input.Trim());

                    if (newCapacity < bookedSeats)
                    {
                        Messages.CapacityBelowBookedSeats.WriteError();
                        continue;
                    }

                    capacity = newCapacity;
                    break;
                }

                // StartDate
                while (true)
                {
                    Messages.EnterTourStartDate.WriteInput();
                    string? input = Console.ReadLine();

                    if (input == null)
                        throw new OperationCanceledException();

                    if (!string.IsNullOrWhiteSpace(input))
                    {
                        if (!DateTime.TryParseExact(
                            input.Trim(),
                            ValidationConstants.TourStartDateFormat,
                            CultureInfo.InvariantCulture,
                            DateTimeStyles.None,
                            out DateTime newStartDate))
                        {
                            Messages.InvalidDateFormat.WriteError();
                            continue;
                        }

                        if (newStartDate != existingTour.StartDate &&
                            newStartDate <= DateTime.Now)
                        {
                            Messages.InvalidTourStartDate.WriteError();
                            continue;
                        }

                        startDate = newStartDate;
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
                        break;
                    }
                    catch (AlreadyExistsException ex)
                    {
                        ex.Message.WriteError();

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
                        var tours = _tourService.SearchTours(keyword);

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


        public void FilterTours()
        {
            try
            {
                Messages.EnterFilterTourName.WriteInput();
                string? name = Console.ReadLine();

                if (name == null)
                    throw new OperationCanceledException();

                decimal? minPrice = null;
                decimal? maxPrice = null;

                // Minimum price
                while (true)
                {
                    Messages.EnterMinPrice.WriteInput();
                    string? input = Console.ReadLine();

                    if (input == null)
                        throw new OperationCanceledException();

                    if (string.IsNullOrWhiteSpace(input))
                        break;

                    if (!ValidationHelper.IsValidDecimal(input))
                    {
                        Messages.InvalidPriceFormat.WriteError();
                        continue;
                    }

                    minPrice = decimal.Parse(
                        input.Trim().Replace(',', '.'),
                        CultureInfo.InvariantCulture);

                    break;
                }

                // Maximum price
                while (true)
                {
                    Messages.EnterMaxPrice.WriteInput();
                    string? input = Console.ReadLine();

                    if (input == null)
                        throw new OperationCanceledException();

                    if (string.IsNullOrWhiteSpace(input))
                        break;

                    if (!ValidationHelper.IsValidDecimal(input))
                    {
                        Messages.InvalidPriceFormat.WriteError();
                        continue;
                    }

                    decimal value = decimal.Parse(
                        input.Trim().Replace(',', '.'),
                        CultureInfo.InvariantCulture);

                    if (minPrice.HasValue && value < minPrice.Value)
                    {
                        Messages.InvalidPriceRange.WriteError();
                        continue;
                    }

                    maxPrice = value;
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

                        int bookedSeats =
                            tour.Capacity - availableSeats;

                        $"Tour: {tour.Name}".WriteInfo();

                        $"Capacity: {tour.Capacity}".WriteInfo();

                        $"{Messages.BookedSeats} {bookedSeats}"
                            .WriteInfo();

                        if (availableSeats == 0)
                        {
                            $"{Messages.AvailableSeats} {availableSeats}"
                                .WriteWarning();
                        }
                        else
                        {
                            $"{Messages.AvailableSeats} {availableSeats}"
                                .WriteSuccess();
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

        public void GetMostBookedTours()
        {
            try
            {
                int topCount = InputHelper.ReadPositiveInteger(
                    Messages.EnterTopCount,
                    Messages.InvalidTopCount);

                var tours = _tourService.GetMostBookedTours(topCount);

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