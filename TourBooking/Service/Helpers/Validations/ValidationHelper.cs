using Service.Helpers.Constants;
using System.Text.RegularExpressions;

namespace Service.Helpers.Validations
{
    public static class ValidationHelper
    {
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
                       System.Globalization.NumberStyles.AllowDecimalPoint,
                       System.Globalization.CultureInfo.InvariantCulture,
                       out _);
        }

        public static bool IsValidId(int? id)
        {
            return id.HasValue &&
                   id.Value >= ValidationConstants.MinValidId;
        }
    }
}