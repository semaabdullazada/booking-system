using Service.Helpers.Constants;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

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
        
        
        public static DateTime ReadDate(string message,DateTime? oldValue=null)
        {
            while (true)
            {
                Console.WriteLine(message);
                string? input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input) && oldValue.HasValue)
                    return oldValue.Value;

                if (!DateTime.TryParse(input, out DateTime result))
                {
                    Console.WriteLine(Messages.InputValidation);
                    continue;
                }
                return result;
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
            }
        }

        public static DateTime? ReadOptionalDate(string message)
        {
            while (true)
            {
                Console.WriteLine(message);
                string? input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                    return null;

                if (DateTime.TryParse(input, out DateTime result))
                    return result;

                Console.WriteLine(Messages.InputValidationDate);
            }
        }

        public static string ReadValidated(string message, Action<string> validate)
        {
            while (true)
            {
                Console.WriteLine(message);
                string input = Console.ReadLine() ?? string.Empty;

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
    }
}
