using System;
namespace ExceptionHandling
{
    public class InnerExceptionQuestion
    {

        public static void Main(string[] args)
        {
            try
            {
                try
                {
                    Console.WriteLine("Enter the first number");
                    int a = Convert.ToInt32(Console.ReadLine());

                    Console.WriteLine("Enter the second number");
                    int b = Convert.ToInt32(Console.ReadLine());

                    int result = a / b;

                }
                catch (DivideByZeroException ce)
                {
                    throw new Exception("Calculation failed", ce);
                }
            }
            catch (Exception ce)
            {
                Console.WriteLine(ce.Message);
                Console.WriteLine(ce.InnerException.Message);
            }
        }
    }
}
