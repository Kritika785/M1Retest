using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace M1Practicee
{
    public abstract class Shape
    {
        public abstract double CalculateArea(double radius);
        public abstract double CalculateArea(double length, double breadth);
    }

    public class Circle : Shape
    {
        public override double CalculateArea(double radius)
        {
            return 3.14 * radius * radius;
        }

        public override double CalculateArea(double length, double breadth)
        {
            return length * breadth;
        }
    }
    public class AbstractClass2
    {

        public static void Main(string[] args)
        {
            Console.Write("Enter circle radius");
            double radius = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Enter rectangle length:");
            double length = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Enter rectangle breadth");
            double breadth = Convert.ToDouble(Console.ReadLine());

            Circle c = new Circle();
            Console.WriteLine("Circle Area : " + c.CalculateArea(radius));
            Console.WriteLine("Rectangle Area : " + c.CalculateArea(length, breadth));
        }
    }
}

