using Service.Helpers.Constants;
using Service.Helpers.Exceptions;
using System.Text.RegularExpressions;
using System.Globalization;
using System.Linq;

namespace Service.Helpers.Validations
{
    public static class ValidationHelper
    {
        // ================= FULL NAME =================

        public static void ValidateFullName(string? fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                throw new ValidationException(
                    Messages.EmptyFullName);

            fullName = fullName.Trim();

            if (fullName.Any(char.IsDigit))
                throw new ValidationException(
                    Messages.FullNameContainsDigits);

            if (Regex.IsMatch(fullName, RegexPatterns.InvalidFullNameCharacters))
                throw new ValidationException(
                    Messages.FullNameInvalidCharacters);

            if (fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length
                < ValidationConstants.MinFullNameParts)
                throw new ValidationException(
                    Messages.FullNameMissingParts);

            if (!Regex.IsMatch(fullName, RegexPatterns.FullName))
                throw new ValidationException(
                    Messages.FullNameInvalidFormat);
        }


        // ================= CUSTOMER NAME =================

        public static void ValidateCustomerName(string? customerName)
        {
            if (string.IsNullOrWhiteSpace(customerName))
                throw new ValidationException(
                    Messages.EmptyCustomerName);

            customerName = customerName.Trim();

            if (customerName.Any(char.IsDigit))
                throw new ValidationException(
                    Messages.CustomerNameContainsDigits);

            if (Regex.IsMatch(customerName, RegexPatterns.InvalidFullNameCharacters))
                throw new ValidationException(
                    Messages.CustomerNameInvalidCharacters);

            if (customerName.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length
                < ValidationConstants.MinFullNameParts)
                throw new ValidationException(
                    Messages.CustomerNameMissingParts);

            if (!Regex.IsMatch(customerName, RegexPatterns.FullName))
                throw new ValidationException(
                    Messages.CustomerNameInvalidFormat);
        }


        // ================= EMAIL =================

        public static void ValidateEmail(string? email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ValidationException(
                    Messages.EmptyEmail);

            email = email.Trim();

            if (email.Length > 254)
                throw new ValidationException(
                    Messages.EmailTooLong);

            if (email.Any(char.IsWhiteSpace))
                throw new ValidationException(
                    Messages.EmailContainsWhitespace);

            if (!email.Contains('@'))
                throw new ValidationException(
                    Messages.EmailMissingAtSign);

            string[] parts = email.Split('@');

            if (parts.Length != 2 || string.IsNullOrEmpty(parts[0]))
                throw new ValidationException(
                    Messages.InvalidEmail);

            if (!Regex.IsMatch(parts[1], RegexPatterns.EmailDomain))
                throw new ValidationException(
                    Messages.EmailInvalidDomain);

            if (!Regex.IsMatch(email, RegexPatterns.Email))
                throw new ValidationException(
                    Messages.InvalidEmail);
        }


        // ================= PASSWORD =================

        public static void ValidatePassword(string? password)
        {
            if (string.IsNullOrWhiteSpace(password))
                throw new ValidationException(
                    Messages.EmptyPassword);

            if (password.Any(char.IsWhiteSpace))
                throw new ValidationException(
                    Messages.PasswordContainsWhitespace);

            if (password.Length < ValidationConstants.MinPasswordLength)
                throw new ValidationException(
                    Messages.PasswordTooShort);

            if (!Regex.IsMatch(password, RegexPatterns.UppercaseLetter))
                throw new ValidationException(
                    Messages.PasswordMissingUppercase);

            if (!Regex.IsMatch(password, RegexPatterns.LowercaseLetter))
                throw new ValidationException(
                    Messages.PasswordMissingLowercase);

            if (!Regex.IsMatch(password, RegexPatterns.Digit))
                throw new ValidationException(
                    Messages.PasswordMissingDigit);

            if (!Regex.IsMatch(password, RegexPatterns.SpecialCharacter))
                throw new ValidationException(
                    Messages.PasswordMissingSpecialCharacter);
        }


        // ================= TOUR NAME =================

        public static void ValidateTourName(string? name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ValidationException(
                    Messages.EmptyTourName);

            name = name.Trim();

            if (Regex.IsMatch(name, RegexPatterns.InvalidTourNameCharacters))
                throw new ValidationException(
                    Messages.TourNameInvalidCharacters);

            if (!Regex.IsMatch(name, RegexPatterns.StartsWithLetter))
                throw new ValidationException(
                    Messages.TourNameInvalidStart);

            if (name.Count(char.IsLetter) < ValidationConstants.MinTourNameLetters)
                throw new ValidationException(
                    Messages.TourNameTooShort);

            if (!Regex.IsMatch(name, RegexPatterns.TourName))
                throw new ValidationException(
                    Messages.TourNameInvalidFormat);
        }


        // ================= DESTINATION =================

        public static void ValidateDestination(string? destination)
        {
            if (string.IsNullOrWhiteSpace(destination))
                throw new ValidationException(
                    Messages.EmptyDestination);

            destination = destination.Trim();

            if (destination.Any(char.IsDigit))
                throw new ValidationException(
                    Messages.DestinationContainsDigits);

            if (Regex.IsMatch(destination, RegexPatterns.InvalidDestinationCharacters))
                throw new ValidationException(
                    Messages.DestinationInvalidCharacters);

            if (destination.Count(char.IsLetter) < ValidationConstants.MinDestinationLetters)
                throw new ValidationException(
                    Messages.DestinationTooShort);

            if (!Regex.IsMatch(destination, RegexPatterns.Destination))
                throw new ValidationException(
                    Messages.DestinationInvalidFormat);
        }


        // ================= POSITIVE INTEGER =================

        public static void ValidatePositiveInteger(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ValidationException(
                    Messages.InvalidIntegerFormat);

            value = value.Trim();

            if (!Regex.IsMatch(value, @"^-?[0-9]+$"))
                throw new ValidationException(
                    Messages.InvalidIntegerFormat);

            if (!int.TryParse(value, out int number))
                throw new ValidationException(
                    Messages.NumberOutOfRange);

            if (number < 0)
                throw new ValidationException(
                    Messages.NegativeNumberNotAllowed);

            if (number == 0)
                throw new ValidationException(
                    Messages.ZeroNotAllowed);

            if (!Regex.IsMatch(value, RegexPatterns.PositiveInteger))
                throw new ValidationException(
                    Messages.InvalidIntegerFormat);
        }


        // ================= DECIMAL =================

        public static void ValidateDecimal(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ValidationException(
                    Messages.InvalidDecimalFormat);

            value = value.Trim().Replace(',', '.');

            if (!Regex.IsMatch(value, @"^-?[0-9]+(?:\.[0-9]+)?$"))
                throw new ValidationException(
                    Messages.InvalidDecimalFormat);

            if (!decimal.TryParse(
                value,
                NumberStyles.AllowLeadingSign |
                NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture,
                out decimal number))
            {
                throw new ValidationException(
                    Messages.NumberOutOfRange);
            }

            if (number < 0)
                throw new ValidationException(
                    Messages.NegativeNumberNotAllowed);

            string[] parts = value.Split('.');

            if (parts.Length == 2 &&
                parts[1].Length > ValidationConstants.PriceDecimalPlaces)
            {
                throw new ValidationException(
                    Messages.PriceTooManyDecimalPlaces);
            }

            if (!Regex.IsMatch(value, RegexPatterns.DecimalNumber))
                throw new ValidationException(
                    Messages.InvalidDecimalFormat);
        }


        // ================= ID =================

        public static void ValidateId(int? id)
        {
            if (!id.HasValue)
                throw new ValidationException(
                    Messages.InvalidId);

            if (id.Value < 0)
                throw new ValidationException(
                    Messages.NegativeNumberNotAllowed);

            if (id.Value == 0)
                throw new ValidationException(
                    Messages.ZeroNotAllowed);

            if (id.Value < ValidationConstants.MinValidId)
                throw new ValidationException(
                    Messages.InvalidId);
        }


        // ================= EXISTING BOOL VALIDATIONS =================

        public static bool IsValidTourName(string? name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;

            name = name.Trim();

            return name.Count(char.IsLetter) >=
                   ValidationConstants.MinTourNameLetters
                   && Regex.IsMatch(name, RegexPatterns.TourName);
        }


        public static bool IsValidDestination(string? destination)
        {
            if (string.IsNullOrWhiteSpace(destination))
                return false;

            destination = destination.Trim();

            return destination.Count(char.IsLetter) >=
                   ValidationConstants.MinDestinationLetters
                   && Regex.IsMatch(destination, RegexPatterns.Destination);
        }


        public static bool IsValidFullName(string? fullName)
        {
            return !string.IsNullOrWhiteSpace(fullName) &&
                   Regex.IsMatch(fullName.Trim(), RegexPatterns.FullName);
        }


        public static bool IsValidEmail(string? email)
        {
            return !string.IsNullOrWhiteSpace(email) &&
                   email.Trim().Length <= 254 &&
                   Regex.IsMatch(email.Trim(), RegexPatterns.Email);
        }


        public static bool IsValidPassword(string? password)
        {
            return !string.IsNullOrWhiteSpace(password) &&
                   password.Length >= ValidationConstants.MinPasswordLength &&
                   !password.Any(char.IsWhiteSpace) &&
                   Regex.IsMatch(password, RegexPatterns.UppercaseLetter) &&
                   Regex.IsMatch(password, RegexPatterns.LowercaseLetter) &&
                   Regex.IsMatch(password, RegexPatterns.Digit) &&
                   Regex.IsMatch(password, RegexPatterns.SpecialCharacter);
        }


        public static bool IsValidPositiveInteger(string? value)
        {
            return !string.IsNullOrWhiteSpace(value) &&
                   Regex.IsMatch(value.Trim(), RegexPatterns.PositiveInteger) &&
                   int.TryParse(value.Trim(), out _);
        }


        public static bool IsValidDecimal(string? value)
        {
            return !string.IsNullOrWhiteSpace(value) &&
                   Regex.IsMatch(value.Trim(), RegexPatterns.DecimalNumber) &&
                   decimal.TryParse(
                       value.Trim().Replace(',', '.'),
                       NumberStyles.AllowDecimalPoint,
                       CultureInfo.InvariantCulture,
                       out _);
        }


        public static bool IsValidId(int? id)
        {
            return id.HasValue &&
                   id.Value >= ValidationConstants.MinValidId;
        }
    }
}