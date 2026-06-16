using System;

namespace StaticAndNonStaticNamespace
{
    public class Employee
    {
        // Static field to keep track of the total number of employees
        private static int totalEmployees = 0;

        // Non-static (instance) fields
        private string name;
        private decimal salary;

        // Non-static (instance) constructor
        public Employee(string name, decimal salary)
        {
            this.name = name;
            this.salary = salary;
            Console.WriteLine("TotalEmpployees" , totalEmployees);
            totalEmployees++;
            Console.WriteLine("TotalEmpployees", totalEmployees);
        }

        // Non-static (instance) method to display employee information
        public void DisplayEmployeeInfo()
        {
            Console.WriteLine($"Employee: {name}, Salary: {salary:C}");
        }

        // Static method to display the total number of employees
        public static void DisplayTotalEmployees()
        {
            Console.WriteLine($"Total Employees: {totalEmployees}");
        }
    }

    class Program
    {
        static void Main()
        {
            // Using non-static (instance) methods and constructor
            Employee emp1 = new Employee("John Doe", 50000);
            emp1.DisplayEmployeeInfo();

            Employee emp2 = new Employee("Jane Smith", 60000);
            emp2.DisplayEmployeeInfo();

            // Using static method
            Employee.DisplayTotalEmployees();


            Console.ReadLine();
        }
    }
}
