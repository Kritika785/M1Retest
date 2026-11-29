using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace M1Practicee
{

    public class InvoiceService
    {
        public static bool IsValidAmount(string text)
        {
            string pattern = @"^(?:0|[1-9][0-9]*)\.[0-9]{2}$";
            bool isMatch = Regex.IsMatch(text, pattern);
            if (isMatch)
            {
                return true;
            }
            return false;
        }
    }
    public class Question9
    {

        public static void Main(string[] args)
        {

            Console.WriteLine("Enter the value");
            string text = Console.ReadLine();

            if (InvoiceService.IsValidAmount(text))
            {
                Console.WriteLine("Accepted");
            }
            else
            {
                Console.WriteLine("Rejected");
            }

        }
    }
}
