using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace M1Practicee

{
    public abstract class Empp
    {
        public string employeeName;
        public int employeeId;

        public Empp(string employeeName, int employeeId)
        {
            this.employeeName = employeeName;
            this.employeeId = employeeId;
        }
        public void DisplayDetails()
        {
            Console.WriteLine("Employee Name :" + employeeName);
            Console.WriteLine("Employee Id: " + employeeId);
        }

        public abstract decimal CalculateSalary();

    }

    public class FullTimeEmployee : Empp
    {
        public int monthlySalary;

        public FullTimeEmployee(string employeeName, int employeeId, int monthlySalary) : base(employeeName, employeeId)
        {
            this.monthlySalary = monthlySalary;
        }

        public override decimal CalculateSalary()
        {
            return monthlySalary - 2000;
        }
    }


    public class EmployeeAttendance
    {

        public static void Main(string[] args)
        {
            Console.WriteLine("Enter Employee Name:");
            string employeeName = Console.ReadLine();

            Console.WriteLine("Enter Employee ID:");
            int employeeId = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter Monthly Salary: ");
            int MonthlySalary = Convert.ToInt32(Console.ReadLine());

            FullTimeEmployee f = new FullTimeEmployee(employeeName, employeeId, MonthlySalary);


            f.DisplayDetails();

            Console.WriteLine("Final Salary :" + f.CalculateSalary());
        }
    }
}
