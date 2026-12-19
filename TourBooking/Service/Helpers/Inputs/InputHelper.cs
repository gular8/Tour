using Service.Helpers.Constants;
using Service.Helpers.Exceptions;
using Service.Helpers.Extensions;
using Service.Helpers.Validations;
using System.Globalization;

namespace Service.Helpers.Inputs
{
    public static class InputHelper
    {
        // ================= REQUIRED STRING =================

        public static string ReadRequiredString(string message,string errorMessage)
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


        // ================= VALIDATED STRING =================

        public static string ReadValidatedString(string message,Action<string?> validator)
        {
            while (true)
            {
                message.WriteInput();
                string? input = Console.ReadLine();

                if (input == null)
                    throw new OperationCanceledException();

                try
                {
                    validator(input);

                    return input.Trim();
                }
                catch (ValidationException ex)
                {
                    ex.Message.WriteError();
                }
            }
        }


        // ================= OPTIONAL STRING =================

        public static string? ReadOptionalString(string message,Action<string?> validator)
        {
            while (true)
            {
                message.WriteInput();
                string? input = Console.ReadLine();

                if (input == null)
                    throw new OperationCanceledException();

                if (string.IsNullOrWhiteSpace(input))
                    return null;

                try
                {
                    validator(input);

                    return input.Trim();
                }
                catch (ValidationException ex)
                {
                    ex.Message.WriteError();
                }
            }
        }


        // ================= POSITIVE INTEGER =================

        public static int ReadPositiveInteger(string message,string errorMessage)
        {
            while (true)
            {
                message.WriteInput();
                string? input = Console.ReadLine();

                if (input == null)
                    throw new OperationCanceledException();

                if (string.IsNullOrWhiteSpace(input))
                {
                    errorMessage.WriteError();
                    continue;
                }

                try
                {
                    ValidationHelper.ValidatePositiveInteger(input);

                    return int.Parse(input.Trim());
                }
                catch (ValidationException ex)
                {
                    ex.Message.WriteError();
                }
            }
        }


        // ================= OPTIONAL POSITIVE INTEGER =================

        public static int? ReadOptionalPositiveInteger(string message)
        {
            while (true)
            {
                message.WriteInput();
                string? input = Console.ReadLine();

                if (input == null)
                    throw new OperationCanceledException();

                if (string.IsNullOrWhiteSpace(input))
                    return null;

                try
                {
                    ValidationHelper.ValidatePositiveInteger(input);

                    return int.Parse(input.Trim());
                }
                catch (ValidationException ex)
                {
                    ex.Message.WriteError();
                }
            }
        }


        // ================= DECIMAL =================

        public static decimal ReadDecimal(string message,string errorMessage)
        {
            while (true)
            {
                message.WriteInput();
                string? input = Console.ReadLine();

                if (input == null)
                    throw new OperationCanceledException();

                if (string.IsNullOrWhiteSpace(input))
                {
                    errorMessage.WriteError();
                    continue;
                }

                try
                {
                    ValidationHelper.ValidateDecimal(input);

                    return decimal.Parse(
                        input.Trim().Replace(',', '.'),
                        CultureInfo.InvariantCulture);
                }
                catch (ValidationException ex)
                {
                    ex.Message.WriteError();
                }
            }
        }


        // ================= OPTIONAL DECIMAL =================

        public static decimal? ReadOptionalDecimal(string message)
        {
            while (true)
            {
                message.WriteInput();
                string? input = Console.ReadLine();

                if (input == null)
                    throw new OperationCanceledException();

                if (string.IsNullOrWhiteSpace(input))
                    return null;

                try
                {
                    ValidationHelper.ValidateDecimal(input);

                    return decimal.Parse(
                        input.Trim().Replace(',', '.'),
                        CultureInfo.InvariantCulture);
                }
                catch (ValidationException ex)
                {
                    ex.Message.WriteError();
                }
            }
        }


        // ================= DATE =================

        public static DateTime ReadDate(string message,string format)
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


        // ================= OPTIONAL DATE =================

        public static DateTime? ReadOptionalDate(string message,string format)
        {
            while (true)
            {
                message.WriteInput();
                string? input = Console.ReadLine();

                if (input == null)
                    throw new OperationCanceledException();

                if (string.IsNullOrWhiteSpace(input))
                    return null;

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


        // ================= CONFIRMATION =================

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


        // ================= PASSWORD =================

        public static string ReadPassword(string message,string errorMessage)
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


        // ================= VALIDATED PASSWORD =================

        public static string ReadValidatedPassword(string message)
        {
            while (true)
            {
                message.WriteInput();
                string? password = Console.ReadLine();

                if (password == null)
                    throw new OperationCanceledException();

                try
                {
                    ValidationHelper.ValidatePassword(password);

                    return password;
                }
                catch (ValidationException ex)
                {
                    ex.Message.WriteError();
                }
            }
        }
    }
}