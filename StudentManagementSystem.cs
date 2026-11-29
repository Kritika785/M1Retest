using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace M1Practicee
{

    public class Student
    {
        private int studentId;
        private string studentName;
        private int marks1;
        private int marks2;
        private int marks3;

        public Student()
        {
            studentId = 0;
            studentName = " ";
            marks1 = 0;
            marks2 = 0;
            marks3 = 0;
        }

        public Student(int studentId, string studentName, int marks1, int marks2, int marks3)
        {
            this.studentId = studentId;
            this.studentName = studentName;
            this.marks1 = marks1;
            this.marks2 = marks2;
            this.marks3 = marks3;
        }
        public void DisplayDetails()
        {
            Console.WriteLine("Student ID :" + studentId);
            Console.WriteLine("Student Name :" + studentName);
            Console.WriteLine("Marks 1 :" + marks1);
            Console.WriteLine("Marks 2 :" + marks2);
            Console.WriteLine("Marks 3 :" + marks3);
        }

        public int CalculateTotal()
        {

            return marks1 + marks2 + marks3;
        }
        public decimal CalculatePercentage()
        {
            return (marks1 + marks2 + marks3) / 3;
        }

        public void UpdateMarks(int newMarks1, int newMarks2, int newMarks3)
        {
            marks1 = newMarks1;
            marks2 = newMarks2;
            marks3 = newMarks3;
        }

    }
    public class StudentManagementSystem
    {
        public static void Main(string[] args)
        {

            Console.Write("Enter Student ID : ");
            int studentId = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Student Name : ");
            string studentName = Console.ReadLine();

            Console.Write("Enter Marks 1 : ");
            int marks1 = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Marks 2: ");
            int marks2 = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Marks 3 : ");
            int marks3 = Convert.ToInt32(Console.ReadLine());

            Student s = new Student(studentId, studentName, marks1, marks2, marks3);

            Console.WriteLine("Student Details :");
            s.DisplayDetails();

            Console.Write("Total Marks :");
            Console.WriteLine("Total Marks:" + s.CalculateTotal());

            Console.Write("Percentage :");
            Console.WriteLine("Percentage :" + s.CalculatePercentage());

            Console.Write("Enter Updated Marks 1 :");
            int newMarks1 = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter Updated Marks 2 :");
            int newMarks2 = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter Updated Marks 3 :");
            int newMarks3 = Convert.ToInt32(Console.ReadLine());

            s.UpdateMarks(newMarks1, newMarks2, newMarks3);

            Console.WriteLine("Updated Student Details:");

            s.DisplayDetails();
            Console.WriteLine("Updated Total Marks:" + s.CalculateTotal());
            Console.WriteLine("Updated Percentage :" + s.CalculatePercentage());




        }
    }
}

