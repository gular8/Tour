using Domain.Models;
using Service.Services;
using Service.Services.IServices;
using Service.Helpers.Constants;
using Service.Helpers.Exceptions;
using Service.Helpers.Extensions;
using Service.Helpers.Validations;
using System.Globalization;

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
                Messages.EnterTourName.WriteInput();
                string name = Console.ReadLine();

                Messages.EnterDestination.WriteInput();
                string destination = Console.ReadLine();

                Messages.EnterTourPrice.WriteInput();
                string priceInput = Console.ReadLine();

                if (!ValidationHelper.IsValidDecimal(priceInput))
                    throw new ValidationException(Messages.InvalidPriceFormat);

                decimal price = decimal.Parse(
                    priceInput.Trim().Replace(',', '.'),
                    CultureInfo.InvariantCulture);

                Messages.EnterCapacity.WriteInput();
                string capacityInput = Console.ReadLine();

                if (!ValidationHelper.IsValidPositiveInteger(capacityInput))
                    throw new ValidationException(Messages.InvalidCapacity);

                int capacity = int.Parse(capacityInput.Trim());

                Messages.EnterTourStartDate.WriteInput();
                string dateInput = Console.ReadLine();

                if (!DateTime.TryParseExact(
                    dateInput?.Trim(),
                    ValidationConstants.TourStartDateFormat,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime startDate))
                    throw new ValidationException(Messages.InvalidDateFormat);

                Tour tour = new Tour
                {
                    Name = name,
                    Destination = destination,
                    Price = price,
                    Capacity = capacity,
                    StartDate = startDate
                };

                _tourService.Create(tour);

                Messages.TourCreated.WriteSuccess();
            }
            catch (ValidationException ex)
            {
                ex.Message.WriteError();
            }
            catch (AlreadyExistsException ex)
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
                Messages.EnterTourId.WriteInput();
                string idInput = Console.ReadLine();

                if (!ValidationHelper.IsValidPositiveInteger(idInput))
                    throw new ValidationException(Messages.InvalidId);

                int id = int.Parse(idInput.Trim());

                var tour = _tourService.GetById(id);

                ShowTourInfo(tour);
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

        public void DeleteTour()
        {
            try
            {
                Messages.EnterTourId.WriteInput();
                string idInput = Console.ReadLine();

                if (!ValidationHelper.IsValidPositiveInteger(idInput))
                    throw new ValidationException(Messages.InvalidId);

                int id = int.Parse(idInput.Trim());

                var tour = _tourService.GetById(id);

                ShowTourInfo(tour);

                Messages.ConfirmTourDelete.WriteWarning();

                string confirmation = Console.ReadLine()?.Trim().ToUpper();

                while (confirmation != "Y" && confirmation != "N")
                {
                    Messages.InvalidConfirmation.WriteError();

                    confirmation = Console.ReadLine()?.Trim().ToUpper();
                }

                if (confirmation == "N")
                {
                    Messages.OperationCancelled.WriteWarning();
                    return;
                }

                _tourService.Delete(id);

                Messages.TourDeleted.WriteSuccess();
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

        public void UpdateTour()
        {
            try
            {
                Messages.EnterTourId.WriteInput();
                string? idInput = Console.ReadLine();

                if (!ValidationHelper.IsValidPositiveInteger(idInput))
                    throw new ValidationException(Messages.InvalidId);

                int id = int.Parse(idInput!.Trim());

                var existTour = _tourService.GetById(id);

                ShowTourInfo(existTour);

                Messages.KeepCurrentValue.WriteWarning();

                Messages.EnterTourName.WriteInput();
                string? name = Console.ReadLine();

                Messages.EnterDestination.WriteInput();
                string? destination = Console.ReadLine();

                Messages.EnterTourPrice.WriteInput();
                string? priceInput = Console.ReadLine();

                decimal price = existTour.Price;

                if (!string.IsNullOrWhiteSpace(priceInput))
                {
                    if (!ValidationHelper.IsValidDecimal(priceInput))
                        throw new ValidationException(Messages.InvalidPriceFormat);

                    price = decimal.Parse(
                        priceInput.Trim().Replace(',', '.'),
                        CultureInfo.InvariantCulture);
                }

                Messages.EnterCapacity.WriteInput();
                string? capacityInput = Console.ReadLine();

                int capacity = existTour.Capacity;

                if (!string.IsNullOrWhiteSpace(capacityInput))
                {
                    if (!ValidationHelper.IsValidPositiveInteger(capacityInput))
                        throw new ValidationException(Messages.InvalidCapacity);

                    capacity = int.Parse(capacityInput.Trim());
                }

                Messages.EnterTourStartDate.WriteInput();
                string? dateInput = Console.ReadLine();

                DateTime startDate = existTour.StartDate;

                if (!string.IsNullOrWhiteSpace(dateInput))
                {
                    if (!DateTime.TryParseExact(
                        dateInput.Trim(),
                        ValidationConstants.TourStartDateFormat,
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out startDate))
                        throw new ValidationException(Messages.InvalidDateFormat);
                }

                Tour tour = new Tour
                {
                    Name = string.IsNullOrWhiteSpace(name)
                        ? existTour.Name : name,

                    Destination = string.IsNullOrWhiteSpace(destination)
                        ? existTour.Destination : destination,

                    Price = price,
                    Capacity = capacity,
                    StartDate = startDate
                };

                _tourService.Update(id, tour);

                Messages.TourUpdated.WriteSuccess();
            }
            catch (ValidationException ex)
            {
                ex.Message.WriteError();
            }
            catch (NotFoundException ex)
            {
                ex.Message.WriteWarning();
            }
            catch (AlreadyExistsException ex)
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
                Messages.EnterTourKeyword.WriteInput();
                string? keyword = Console.ReadLine();

                var tours = _tourService.SearchTours(keyword);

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


        public void FilterTours()
        {
            try
            {
                Messages.EnterFilterTourName.WriteInput();
                string? name = Console.ReadLine();

                Messages.EnterMinPrice.WriteInput();
                string? minPriceInput = Console.ReadLine();

                decimal? minPrice = null;

                if (!string.IsNullOrWhiteSpace(minPriceInput))
                {
                    if (!ValidationHelper.IsValidDecimal(minPriceInput))
                        throw new ValidationException(Messages.InvalidPriceFormat);

                    minPrice = decimal.Parse(
                        minPriceInput.Trim().Replace(',', '.'),
                        CultureInfo.InvariantCulture);
                }

                Messages.EnterMaxPrice.WriteInput();
                string? maxPriceInput = Console.ReadLine();

                decimal? maxPrice = null;

                if (!string.IsNullOrWhiteSpace(maxPriceInput))
                {
                    if (!ValidationHelper.IsValidDecimal(maxPriceInput))
                        throw new ValidationException(Messages.InvalidPriceFormat);

                    maxPrice = decimal.Parse(
                        maxPriceInput.Trim().Replace(',', '.'),
                        CultureInfo.InvariantCulture);
                }

                Messages.EnterSortBy.WriteInput();

                "1. Name".WriteInfo();
                "2. Destination".WriteInfo();
                "3. Price".WriteInfo();
                "4. Capacity".WriteInfo();
                "5. StartDate".WriteInfo();
                "6. CreatedAt".WriteInfo();

                "Press Enter for default sorting.".WriteInfo();

                string? sortBy = Console.ReadLine()?.Trim().ToLower();

                switch (sortBy)
                {
                    case "1":
                        sortBy = "name";
                        break;

                    case "2":
                        sortBy = "destination";
                        break;

                    case "3":
                        sortBy = "price";
                        break;

                    case "4":
                        sortBy = "capacity";
                        break;

                    case "5":
                        sortBy = "startdate";
                        break;

                    case "6":
                        sortBy = "createdat";
                        break;
                }

                Messages.EnterSortDirection.WriteInput();
                string? sortDirection = Console.ReadLine();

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
                Messages.EnterTourId.WriteInput();
                string? idInput = Console.ReadLine();

                if (!ValidationHelper.IsValidPositiveInteger(idInput))
                    throw new ValidationException(Messages.InvalidId);

                int id = int.Parse(idInput!.Trim());

                var tour = _tourService.GetById(id);

                int availableSeats = _tourService.GetAvailableSeats(id);

                int bookedSeats = tour.Capacity - availableSeats;

                $"Tour: {tour.Name}".WriteInfo();

                $"Capacity: {tour.Capacity}".WriteInfo();

                $"{Messages.BookedSeats} {bookedSeats}".WriteInfo();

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

        public void GetMostBookedTours()
        {
            try
            {
                Messages.EnterTopCount.WriteInput();
                string? topCountInput = Console.ReadLine();

                if (!ValidationHelper.IsValidPositiveInteger(topCountInput))
                    throw new ValidationException(Messages.InvalidTopCount);

                int topCount = int.Parse(topCountInput!.Trim());

                var tours = _tourService.GetMostBookedTours(topCount);

                Messages.MostBookedToursTitle.WriteTitle();

                int rank = 1;

                foreach (var tour in tours)
                {
                    int availableSeats =
                        _tourService.GetAvailableSeats(tour.Id);

                    int bookedSeats = tour.Capacity - availableSeats;

                    $"Rank: {rank}".WriteTitle();

                    $"ID: {tour.Id}".WriteInfo();

                    $"Name: {tour.Name}".WriteInfo();

                    $"Destination: {tour.Destination}".WriteInfo();

                    $"Price: {tour.Price:F2} {Messages.Currency}".WriteInfo();

                    $"Capacity: {tour.Capacity}".WriteInfo();

                    $"{Messages.BookedSeats} {bookedSeats}".WriteSuccess();

                    $"{Messages.AvailableSeats} {availableSeats}".WriteInfo();

                    Console.WriteLine("----------------------------------------");

                    rank++;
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


    }
}