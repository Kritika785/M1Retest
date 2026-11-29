using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace M1Practicee
{

    public class ProductValidator
    {
        public bool isValidCode(string code)
        {
            string pattern = @"^SC-[A-Z]{3}-\d{4}$";
            bool isMatch = Regex.IsMatch(code, pattern);
            if (isMatch) return true;
            return false;
        }
    }
    public class Question8
    {
        public static void Main(string[] args)
        {
            ProductValidator pv = new ProductValidator();
            Console.WriteLine("eNTER THE WORD");
            string code = Console.ReadLine();

            bool result = pv.isValidCode(code);
            if (result)
            {
                Console.WriteLine("Valid product code");
            }
            else
            {
                Console.WriteLine("Null");
            }


        }
    }
}

