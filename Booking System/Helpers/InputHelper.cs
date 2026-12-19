using Service.Helpers.Constants;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Booking_System.Helpers
{
    public static class InputHelper
    {
        public static string ReadString(string message, string? oldValue = null)
        {
            while (true)
            {
                Console.WriteLine(message);
                string? input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    if (oldValue != null)
                        return oldValue;

                    Console.WriteLine(Messages.InputValidation);
                    continue;
                }

                return input.Trim();
            }
        }
        public static int ReadInt(string message, int? oldValue = null)
        {
            while (true)
            {
                Console.WriteLine(message);
                string? input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input) && oldValue.HasValue)
                    return oldValue.Value;

                if (!int.TryParse(input,out int result))
                {
                    Console.WriteLine(Messages.InputValidationInt);
                    continue;
                }
                return result;
            }
        }


        public static decimal ReadDecimal(string message, decimal? oldValue = null)
        {
            while (true)
            {
                Console.WriteLine(message);
                string? input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input) && oldValue.HasValue)
                    return oldValue.Value;

                if (!decimal.TryParse(input, out decimal result))
                {
                    Console.WriteLine(Messages.InputValidationDecimal);
                    continue;
                }
                return result;
            }
        }


        public static DateTime ReadDate(string message, DateTime? oldValue = null)
        {
            while (true)
            {
                Console.WriteLine(message);
                string? input = Console.ReadLine()?.Trim();

                if (string.IsNullOrWhiteSpace(input) && oldValue.HasValue)
                    return oldValue.Value;

                if (DateTime.TryParseExact(input, "dd.MM.yyyy",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out DateTime result))
                {
                    return result;
                }

                Console.WriteLine(Messages.InvalidDateFormat);
                if (input?.Trim().ToLower() == "q")
                {
                    throw new OperationCanceledException();
                }
            }
        }

        public static int ReadOptionalInt(string message, int oldValue)
        {
            while (true)
            {
                Console.WriteLine($"{message} ({oldValue}): ");
                string? input = Console.ReadLine();

                if (string.IsNullOrEmpty(input))
                {
                    return oldValue;
                }

                if(int.TryParse(input,out int result))
                {
                    return result;
                }
                Console.WriteLine(Messages.InputValidationInt);
                if (input?.Trim().ToLower() == "q")
                {
                    throw new OperationCanceledException();
                }
            }
        }

        public static string? ReadOptionalString(string message)
        {
            Console.WriteLine(message);
            string? input = Console.ReadLine();

            return string.IsNullOrWhiteSpace(input) ? null : input.Trim();
        }
        public static decimal? ReadOptionalDecimal(string message)
        {
            while (true)
            {
                Console.WriteLine(message);
                string? input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                    return null;

                if (decimal.TryParse(input, out decimal result))
                    return result;

                Console.WriteLine(Messages.InputValidationDecimal);
                if (input?.Trim().ToLower() == "q")
                {
                    throw new OperationCanceledException();
                }
            }
        }

        public static DateTime? ReadOptionalDate(string message)
        {
            while (true)
            {
                Console.WriteLine(message);
                string? input = Console.ReadLine()?.Trim();

                if (string.IsNullOrWhiteSpace(input))
                    return null;

                if (DateTime.TryParseExact(input, "dd.MM.yyyy",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out DateTime result))
                {
                    return result;
                }

                Console.WriteLine(Messages.InvalidDateFormat);
                if (input?.Trim().ToLower() == "q")
                {
                    throw new OperationCanceledException();
                }
            }
        }
        public static bool TryReadValidated(string message,Action<string> validator, out string value)
        {
            while (true)
            {
                Console.WriteLine(message + " (q to back)");
                value = Console.ReadLine() ?? string.Empty;

                if (value.Trim().ToLowerInvariant() == "q")
                    return false;

                try
                {
                    validator(value);
                    return true;
                }
                catch (ValidationException ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }
        public static string ReadValidated(string message, Action<string> validate)
        {
            while (true)
            {
                Console.WriteLine(message);
                string input = Console.ReadLine() ?? string.Empty;

                if (input.Trim().ToLowerInvariant() == "q")
                    throw new OperationCanceledException();

                try
                {
                    validate(input);
                    return input;
                }
                catch (ValidationException ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }
        //destination ve name ucun validasiyalar
        public static string ReadText(string message,bool allowNumbers = false, string? oldValue = null)
        {
            while (true)
            {
                string input = ReadString(message, oldValue);

                string pattern = allowNumbers? @"^[\p{L}0-9 '-]+$": @"^[\p{L} '-]+$";

                if (Regex.IsMatch(input, pattern) && input.Any(char.IsLetter))
                    return input;

                Console.WriteLine(Messages.InvalidInput);
            }
        }
        public static int ReadPositiveInt(string message, int? oldValue = null)
        {
            while (true)
            {
                int value = ReadInt(message, oldValue);

                if (value > 0)
                    return value;

                Console.WriteLine("Value must be greater than zero.");
            }
        }
        public static decimal ReadPositiveDecimal(string message, decimal? oldValue = null)
        {
            while (true)
            {
                decimal value = ReadDecimal(message, oldValue);

                if (value > 0)
                    return value;

                Console.WriteLine("Price must be greater than zero.");
            }
        }

        public static DateTime ReadFutureDate(string message, DateTime? oldValue = null)
        {
            while (true)
            {
                DateTime date = ReadDate(message, oldValue);

                if (date.Date >= DateTime.Today)
                    return date;

                Console.WriteLine("Date cannot be in the past.");
            }
        }
        public static int ReadCapacity(string message, int? oldValue = null)
        {
            while (true)
            {
                int capacity = ReadInt(message, oldValue);

                if (capacity >= 1 && capacity <= 1000)
                    return capacity;

                Console.WriteLine(Messages.InvalidTourCapacity);
            }
        }

        public static bool TryReadId(string message, out int id)
        {
            while (true)
            {
                Console.WriteLine(message + " (q to back)");
                string? input = Console.ReadLine();

                if (input == "q")
                {
                    id = 0;
                    return false;
                }

                if (int.TryParse(input, out id) && id > 0)
                    return true;

                Console.WriteLine(Messages.InvalidInput);
            }
        }

        public static decimal? ReadOptionalPrice(string message, decimal minValue = 0)
        {
            while (true)
            {
                decimal? price = ReadOptionalDecimal(message);

                if (!price.HasValue || price.Value >= minValue)
                    return price;

                Console.WriteLine($"Price cannot be less than {minValue}.");

            }
        }

        public static bool TryReadSeatCount(string message, int oldValue, out int seatCount)
        {
            while (true)
            {
                Console.WriteLine(message + " (q to back)");
                string? input = Console.ReadLine();

                if (input?.Trim().ToLowerInvariant() == "q")
                {
                    seatCount = 0;
                    return false;
                }

                if (string.IsNullOrWhiteSpace(input))
                {
                    seatCount = oldValue;
                    return true;
                }

                if (int.TryParse(input, out seatCount) && seatCount > 0)
                    return true;

                Console.WriteLine(Messages.InvalidInput);
            }
        }


    }
}
