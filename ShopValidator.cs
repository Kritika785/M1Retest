using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace M1M1
{

    public class InvalidGadgetException : System.Exception
    {
        public InvalidGadgetException(string message) : base(message)
        {

        }
    }

    public class GadgetValidatorUtil
    {
        public bool validateGadgetID(string gadgetID)
        {
            string pattern = @"^[A-Z][0-9]{3}$";
            if (Regex.IsMatch(gadgetID, pattern))
            {
                return true;
            }

            else
            {
                throw new InvalidGadgetException("Invalid gadget ID");
            }
        }

        public bool validateWarrantyPeriod(int period)
        {
            if (period >= 6 && period <= 36)
            {
                return true;
            }
            else
            {
                throw new InvalidGadgetException("Invalid warranty period");
            }
        }
    }
    public class ShopValidator
    {

        public static void Main(string[] args)
        {
            Console.WriteLine("Enter the number of gadget entries");
            int entries = Convert.ToInt32(Console.ReadLine());

            GadgetValidatorUtil util = new GadgetValidatorUtil();

            try
            {
                for (int i = 1; i < entries; i++)
                {
                    Console.WriteLine($"Enter gadget {i} details ");
                    string input = Console.ReadLine();

                    string[] details = input.Split(":");

                    if (details.Length >= 3)
                    {
                        string gadgetID = details[0];
                        string gadgetType = details[1];
                        int period = Convert.ToInt32(details[2]);

                        util.validateGadgetID(gadgetID);
                        util.validateWarrantyPeriod(period);

                    }
                }
                Console.WriteLine("Warranty accepted, stock updated");
            }
            catch (InvalidGadgetException e)
            {
                Console.WriteLine(e.Message);
            }
            catch (System.Exception e)
            {
                Console.WriteLine(e.Message);
            }

        }
    }
}

