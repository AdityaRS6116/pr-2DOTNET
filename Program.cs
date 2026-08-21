using System;
using System.Xml.Linq;

namespace LAB3
{
    class Employee
    {
        public int EmployeeId;
        public string EnployeeName;
        public int BasicSalary;
        public Double NetSalary;
        public void AcceptDetails()
        {
            Console.WriteLine("----------------------");
            Console.WriteLine("Enter Employee Id: ");
            EmployeeId = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter Employee Name: ");
            EnployeeName = Console.ReadLine();
            Console.WriteLine("Enter Basic Salary: ");
            BasicSalary = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("----------------------");
        }
        public void DisplayDetails()
        {
            Console.WriteLine("-----------------------");
            Console.WriteLine("Enployee Id: " + EmployeeId);
            Console.WriteLine("Enployee Name: " + EnployeeName);
            Console.WriteLine("Net Salary: " + NetSalary);
            Console.WriteLine("-----------------------");
        }
        public virtual void CalculateSalary()
        {

        }
    }

    class FullTimeEnployee : Employee
    {
        public override void CalculateSalary()
        {
            Double HRA = BasicSalary * 0.20;
            Double DA = BasicSalary * 0.10;
            NetSalary = BasicSalary + HRA + DA;
        }
    }

    class PartTimeEnployee : Employee
    {
        public override void CalculateSalary()
        {
            NetSalary = BasicSalary;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Select the type of employee:");
            Console.WriteLine("1. Full Time Employee");
            Console.WriteLine("2. Part Time Employee");
            Console.WriteLine("Enter your choice (1 or 2):");
            int choice = Convert.ToInt32(Console.ReadLine());
            if (choice == 1)
            {
                Employee emp = new FullTimeEnployee();
                emp.AcceptDetails();
                emp.CalculateSalary();
                emp.DisplayDetails();

            }
            else if (choice == 2)
            {
                Employee emp = new PartTimeEnployee();
                emp.AcceptDetails();
                emp.CalculateSalary();
                emp.DisplayDetails();
            }
            else
            {
                Console.WriteLine("Invalid choice.");
            }
        }
    }
}