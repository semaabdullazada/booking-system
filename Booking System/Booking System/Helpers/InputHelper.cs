using Service.Helpers.Constants;
using System;
using System.Collections.Generic;
using System.Text;

namespace Booking_System.Helpers
{
    public static class InputHelper
    {
        public static string ReadString(string message)
        {
            while (true)
            {
                Console.WriteLine(message);
                string? input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input))
            {
                    Console.WriteLine(Messages.InputValidation);
                    continue;
            }
                return input.Trim();
            }
        }

        public static int ReadInt(string message)
        {
            while (true)
            {
                Console.WriteLine(message);
                string? input = Console.ReadLine();
                if (!int.TryParse(input,out int result))
                {
                    Console.WriteLine(Messages.InputValidationInt);
                    continue;
                }
                return result;
            }
        }


        public static decimal ReadDecimal(string message)
        {
            while (true)
            {
                Console.WriteLine(message);
                string? input = Console.ReadLine();
                if(!decimal .TryParse(input,out decimal result))
                {
                    Console.WriteLine(Messages.InputValidationDecimal);
                    continue;
                }
                return result;
            }
        }
        
        
        public static DateTime ReadDate(string message)
        {
            while (true)
            {
                Console.WriteLine(message);
                string? input = Console.ReadLine();
                if (!DateTime.TryParse(input, out DateTime result))
                {
                    Console.WriteLine(Messages.InputValidation);
                    continue;
                }
                return result;
            }
        }
    }
}
