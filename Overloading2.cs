using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace M1Practicee
{
    public class AreaCalculator
    {
        public double CalculateArea(double r)
        {
            return 3.14 * r * r;   //math.PI can also be used in place of 3.147
        }

        public double CalculateArea(int l, int b)
        {
            return l * b;
        }

        public int CalculateArea(int s)
        {
            return s * s;
        }
        public double CalculateArea(double br, double he)
        {
            return 0.5 * br * he;
        }
    }
    public class Overloading2
    {

        public static void Main(string[] args)
        {
            AreaCalculator areaCalculator = new AreaCalculator();
            Console.WriteLine("Enter radius of circle:");
            double r = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Enter length of the rectangle ");
            int l = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter breadth of rectangle");
            int b = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter side of square:");
            int s = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter base of triangle:");
            double br = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Enter height of triangle:");
            double he = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Area of Circle:" + areaCalculator.CalculateArea(r));


            Console.WriteLine("Area of Rectangle :" + areaCalculator.CalculateArea(l, b));

            Console.WriteLine("Area of Square" + areaCalculator.CalculateArea(s));

            Console.WriteLine("Area of Triangle:" + areaCalculator.CalculateArea(br, he));


        }
    }
}
