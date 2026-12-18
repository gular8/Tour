using Service.Helpers.Constants;
using Service.Helpers.Extensions;
using Service.Helpers.Validations;
using System.Globalization;

namespace Service.Helpers.Inputs
{
    public static class InputHelper
    {
        public static string ReadRequiredString(
            string message,
            string errorMessage)
        {
            while (true)
            {
                message.WriteInput();
                string? input = Console.ReadLine();

                if (input == null)
                    throw new OperationCanceledException();

                if (!string.IsNullOrWhiteSpace(input))
                    return input.Trim();

                errorMessage.WriteError();
            }
        }

        public static int ReadPositiveInteger(
            string message,
            string errorMessage)
        {
            while (true)
            {
                message.WriteInput();
                string? input = Console.ReadLine();

                if (input == null)
                    throw new OperationCanceledException();

                if (ValidationHelper.IsValidPositiveInteger(input))
                    return int.Parse(input.Trim());

                errorMessage.WriteError();
            }
        }

        public static decimal ReadDecimal(
            string message,
            string errorMessage)
        {
            while (true)
            {
                message.WriteInput();
                string? input = Console.ReadLine();

                if (input == null)
                    throw new OperationCanceledException();

                if (ValidationHelper.IsValidDecimal(input))
                {
                    return decimal.Parse(
                        input.Trim().Replace(',', '.'),
                        CultureInfo.InvariantCulture);
                }

                errorMessage.WriteError();
            }
        }

        public static DateTime ReadDate(
            string message,
            string format)
        {
            while (true)
            {
                message.WriteInput();
                string? input = Console.ReadLine();

                if (input == null)
                    throw new OperationCanceledException();

                if (DateTime.TryParseExact(
                    input.Trim(),
                    format,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime date))
                {
                    return date;
                }

                Messages.InvalidDateFormat.WriteError();
            }
        }

        public static bool ReadConfirmation(string message)
        {
            while (true)
            {
                message.WriteWarning();

                string? input =
                    Console.ReadLine()?.Trim().ToUpperInvariant();

                if (input == null)
                    throw new OperationCanceledException();

                if (input == "Y")
                    return true;

                if (input == "N")
                    return false;

                Messages.InvalidConfirmation.WriteError();
            }
        }

        public static string ReadPassword(
            string message,
            string errorMessage)
        {
            while (true)
            {
                message.WriteInput();
                string? password = Console.ReadLine();

                if (password == null)
                    throw new OperationCanceledException();

                if (!string.IsNullOrWhiteSpace(password))
                    return password;

                errorMessage.WriteError();
            }
        }
    }
}