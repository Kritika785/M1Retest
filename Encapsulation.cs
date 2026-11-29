using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace M1Practicee
{

    public class Employeee
    {
        private int employeeId;

        private string employeeName;

        private decimal salary;


        public Employeee(int employeeId, string employeeName, decimal salary)
        {
            this.employeeId = employeeId;
            this.employeeName = employeeName;
            if (salary >= 0)
            {
                this.salary = salary;
            }
            else
            {
                this.salary = 0;
                Console.WriteLine("Invalid Salary!");
            }
        }


        public int EmployeeId
        {
            get
            {
                return employeeId;
            }
            set
            {
                employeeId = value;
            }
        }
        public string EmployeeName
        {
            get
            {
                return employeeName;
            }
            set
            {
                employeeName = value;
            }
        }

        public decimal Salary
        {
            get
            {
                return salary;
            }
            set
            {
                if (value >= 0)
                {
                    salary = value;
                }
                else
                {
                    Console.WriteLine("Invalid Salary! Salary cannot be negative");
                }
            }
        }


        public void DisplayDetails()
        {
            Console.WriteLine("Employee ID : " + EmployeeId);
            Console.WriteLine("Employee Name : " + EmployeeName);
            Console.WriteLine("Salary : " + Salary);
        }

        //public void UpdateSalary(int newSalary)
        //{
        //    salary = newSalary;
        //}
    }
    public class Encapsulation
    {
        public static void Main(string[] args)
        {
            Console.Write("Enter Employee ID : ");
            int employeeId = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Employee Name :");
            string employeeName = Console.ReadLine();

            Console.WriteLine("Enter Salary :");
            decimal salary = Convert.ToDecimal(Console.ReadLine());

            Employeee ee = new Employeee(employeeId, employeeName, salary);
            Console.WriteLine("Enter New Salary: ");
            decimal newSalary = Convert.ToDecimal(Console.ReadLine());
            ee.Salary = newSalary;


            Console.WriteLine("Employee Details");
            ee.DisplayDetails();



            Console.WriteLine("Updated Details");
            ee.DisplayDetails();

        }
    }
}
