namespace Service.Helpers.Constants
{
    public static class Messages
    {
        // ================= GENERAL MESSAGES =================

        public const string InvalidId = "Id must be greater than zero.";
        public const string InvalidInput = "Invalid input. Please try again.";
        public const string InvalidMenuInput = "Please select a valid operation.";
        public const string InvalidSortDirection = "Please enter ASC or DESC.";
        public const string InvalidSortBy = "Invalid sorting option.";
        public const string InvalidDateFormat = "Invalid date format.";
        public const string InvalidDateRange = "Start date cannot be greater than end date.";
        public const string InvalidPriceRange = "Minimum price cannot be greater than maximum price.";
        public const string InvalidPriceFormat = "Price cannot contain more than two decimal places.";
        public const string InvalidConfirmation = "Please enter Y or N.";
        public const string OperationCancelled = "Operation cancelled.";
        public const string UnexpectedError = "An unexpected error occurred.";
        public const string ApplicationClosed = "Application closed successfully.";
        public const string SelectOperation = "Please select an operation:";
        public const string KeepCurrentValue = "Press Enter to keep the current value.";


        // ================= TOUR VALIDATION =================

        public const string NullTour = "Tour cannot be null.";
        public const string EmptyTourName = "Tour name cannot be empty.";
        public const string InvalidTourName = "Tour name contains invalid characters.";
        public const string EmptyDestination = "Destination cannot be empty.";
        public const string InvalidDestination = "Destination must contain only letters, spaces and hyphens.";
        public const string InvalidTourPrice = "Tour price must be at least 10 AZN.";
        public const string InvalidCapacity = "Capacity must be greater than zero.";
        public const string InvalidTourStartDate = "Tour start date cannot be in the past.";
        public const string TourAlreadyExists = "A tour with the same name already exists on this date.";
        public const string EnterTourStartDate = "Enter tour start date and time (dd.MM.yyyy HH:mm):";
        public const string TourNotFound = "Tour not found.";
        public const string EmptyTourList = "No tours available.";
        public const string TourHasBookings = "Tour cannot be deleted because it has bookings.";
        public const string CapacityBelowBookedSeats = "Capacity cannot be less than the number of actively booked seats.";
        public const string InvalidTopCount = "Top count must be greater than zero.";
        public const string InvalidFilterPrice = "Filter price cannot be negative.";
        public const string NoMatchingTours = "No matching tours found.";
        public const string NoBookedTours = "No tours with active bookings found.";
        public const string TourNameTooShort = "Tour name must contain at least 3 letters.";
        public const string TourNameInvalidStart = "Tour name must start with a letter.";
        public const string TourNameInvalidCharacters = "Tour name contains invalid special characters.";
        public const string TourNameInvalidFormat = "Tour name does not follow the required format.";
        public const string DestinationTooShort = "Destination must contain at least 3 letters.";
        public const string DestinationContainsDigits = "Destination cannot contain digits.";
        public const string DestinationInvalidCharacters = "Destination can only contain letters, spaces and hyphens.";
        public const string DestinationInvalidFormat = "Destination does not follow the required format.";
        public const string InvalidIntegerFormat = "Please enter a valid whole number.";
        public const string InvalidDecimalFormat = "Please enter a valid decimal number.";
        public const string NegativeNumberNotAllowed = "Negative numbers are not allowed.";
        public const string ZeroNotAllowed = "Value must be greater than zero.";
        public const string NumberOutOfRange = "The entered number is too large or out of range.";
        public const string PriceTooManyDecimalPlaces = "Price cannot contain more than two decimal places.";


        // ================= TOUR SUCCESS MESSAGES =================

        public const string TourCreated = "Tour created successfully.";
        public const string TourUpdated = "Tour updated successfully.";
        public const string TourDeleted = "Tour deleted successfully.";


        // ================= TOUR INPUT MESSAGES =================

        public const string EnterTourId = "Enter tour ID:";
        public const string EnterTourName = "Enter tour name:";
        public const string EnterDestination = "Enter destination:";
        public const string EnterTourPrice = "Enter price per person (minimum 10 AZN):";
        public const string EnterCapacity = "Enter tour capacity:";
        public const string EnterTourKeyword = "Enter tour name or destination to search:";
        public const string EnterFilterTourName = "Enter tour name to filter (optional):";
        public const string EnterMinPrice = "Enter minimum price (optional):";
        public const string EnterMaxPrice = "Enter maximum price (optional):";
        public const string EnterSortBy = "Enter sorting property:";
        public const string EnterSortDirection = "Enter sort direction (1 - ASC, 2 - DESC):";
        public const string EnterTopCount = "Enter the number of most booked tours:";
        public const string ConfirmTourDelete = "Are you sure you want to delete this tour? (Y/N):";


        // ================= BOOKING VALIDATION =================

        public const string NullBooking = "Booking cannot be null.";
        public const string BookingNotFound = "Booking not found.";
        public const string EmptyCustomerName = "Customer name cannot be empty.";
        public const string InvalidCustomerName = "Customer name must contain at least two valid name parts.";
        public const string InvalidSeatCount = "Seat count must be greater than zero.";
        public const string InsufficientSeats = "There are not enough available seats for this booking.";
        public const string TourAlreadyStarted = "Booking is not allowed for a tour that has already started.";
        public const string BookingAlreadyCancelled = "This booking has already been cancelled.";
        public const string CancelledBookingCannotBeUpdated = "A cancelled booking cannot be updated.";
        public const string InvalidBookingStatus = "Invalid booking status.";
        public const string EmptyBookingList = "No bookings available.";
        public const string EmptyActiveBookingList = "No active bookings available.";
        public const string NoBookingsForTour = "No bookings found for this tour.";
        public const string NoMatchingBookings = "No matching bookings found.";
        public const string InvalidTotalPrice = "Booking total price is invalid.";
        public const string NoAvailableTours = "There are no available tours for booking.";


        // ================= BOOKING SUCCESS MESSAGES =================

        public const string BookingCreated = "Booking created successfully.";
        public const string BookingUpdated = "Booking updated successfully.";
        public const string BookingDeleted = "Booking deleted successfully.";
        public const string BookingCancelled = "Booking cancelled successfully. Reserved seats are now available.";


        // ================= BOOKING INPUT MESSAGES =================

        public const string EnterBookingId = "Enter booking ID:";
        public const string EnterCustomerName = "Enter customer full name:";
        public const string EnterSeatCount = "Enter number of seats:";
        public const string EnterCustomerKeyword = "Enter customer name to search:";
        public const string EnterBookingStatus = "Select status (1 - Active, 2 - Cancelled, Enter - All):";
        public const string EnterStartDate = "Enter start date (dd.MM.yyyy, optional):";
        public const string EnterEndDate = "Enter end date (dd.MM.yyyy, optional):";
        public const string ConfirmBookingDelete = "Are you sure you want to delete this booking? (Y/N):";
        public const string ConfirmBookingCancel = "Are you sure you want to cancel this booking? (Y/N):";


        // ================= USER VALIDATION =================

        public const string NullUser = "User cannot be null.";
        public const string EmptyFullName = "Full name cannot be empty.";
        public const string InvalidFullName = "Full name must contain at least two valid name parts.";
        public const string FullNameAlreadyExists = "This full name is already registered.";
        public const string EmptyEmail = "Email cannot be empty.";
        public const string InvalidEmail = "Invalid email format.";
        public const string EmailAlreadyExists = "This email is already registered.";
        public const string EmptyPassword = "Password cannot be empty.";
        public const string InvalidPassword = "Password must contain at least 8 characters, one uppercase letter, one lowercase letter, one digit and one allowed special character.";
        public const string EmptyConfirmPassword = "Confirm password cannot be empty.";
        public const string PasswordsDoNotMatch = "Passwords do not match.";
        public const string InvalidCredentials = "Invalid email or password.";
        public const string ConfirmLoginRetry = "Would you like to try again? (Y/N):";
        public const string ConfirmRetry = "Would you like to try again? (Y/N):";
        public const string FullNameContainsDigits = "Full name cannot contain digits.";
        public const string FullNameInvalidCharacters = "Full name contains invalid special characters.";
        public const string FullNameMissingParts = "Please enter both your first name and last name.";
        public const string FullNameInvalidFormat = "Name parts must start and end with a letter.";
        public const string CustomerNameContainsDigits = "Customer name cannot contain digits.";
        public const string CustomerNameInvalidCharacters = "Customer name contains invalid special characters.";
        public const string CustomerNameMissingParts = "Please enter the customer's first name and last name.";
        public const string CustomerNameInvalidFormat = "Customer name parts must start and end with a letter.";
        public const string EmailContainsWhitespace = "Email cannot contain spaces.";
        public const string EmailMissingAtSign = "Email must contain an @ symbol.";
        public const string EmailInvalidDomain = "Please enter a valid email domain.";
        public const string EmailTooLong = "Email cannot exceed 254 characters.";
        public const string PasswordTooShort = "Password must contain at least 8 characters.";
        public const string PasswordMissingUppercase = "Password must contain at least one uppercase letter.";
        public const string PasswordMissingLowercase = "Password must contain at least one lowercase letter.";
        public const string PasswordMissingDigit = "Password must contain at least one digit.";
        public const string PasswordMissingSpecialCharacter = "Password must contain at least one allowed special character.";
        public const string PasswordContainsWhitespace = "Password cannot contain whitespace.";


        // ================= USER SUCCESS MESSAGES =================

        public const string RegistrationSuccessful = "Registration completed successfully.";
        public const string LoginSuccessful = "Login successful.";
        public const string LogoutSuccessful = "You have successfully logged out.";


        // ================= USER INPUT MESSAGES =================

        public const string EnterFullName = "Enter your full name:";
        public const string EnterEmail = "Enter your email:";
        public const string EnterPassword = "Enter your password:";
        public const string EnterConfirmPassword = "Confirm your password:";


        // ================= DISPLAY MESSAGES =================

        public const string MainMenuTitle = "========== TOUR BOOKING SYSTEM ==========";
        public const string AuthMenuTitle = "========== LOGIN / REGISTER ==========";
        public const string TourListTitle = "========== TOUR LIST ==========";
        public const string BookingListTitle = "========== BOOKING LIST ==========";
        public const string MostBookedToursTitle = "========== MOST BOOKED TOURS ==========";
        public const string RegistrationTitle = "========== REGISTRATION ==========";
        public const string LoginTitle = "========== LOGIN ==========";
        public const string AvailableSeats = "Available seats:";
        public const string BookedSeats = "Booked seats:";
        public const string TotalPrice = "Total price:";
        public const string Currency = "AZN";
    }
}
