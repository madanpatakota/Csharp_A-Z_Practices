using System;

#region About Polymorphism
/*
Polymorphism is a fundamental concept in object-oriented programming (OOP) that allows
objects of different types to be treated as objects of the same type.

Polymorphism means "many forms", where the same method behaves differently
based on input parameters or object type.

There are two main types of polymorphism:
1. Compile-time polymorphism (static binding)
2. Run-time polymorphism (dynamic binding)

Compile-time polymorphism is achieved using method overloading.
*/
#endregion

namespace EmployeeSalarySystem_CompileTimePolymorphism
{
    public class EmployeeSalaryCalculation
    {
        // Fixed monthly salary - Normal employees like perminent or contract 
        public double CalculateSalary(double monthlySalary)
        {
            return monthlySalary;
        }

        // Hourly-based salaries employees - Company Advocates 
        public double CalculateSalary(int hoursWorked, int hourlyRate)
        {
            return hoursWorked * hourlyRate;
        }

        // Sales-based salary - Marketing People
        public double CalculateSalary(double salesAmount, double commissionRate, bool isSales)
        {
            return salesAmount * commissionRate;
        }

        // Freelancer salary with bonus
        public double CalculateSalary(int hoursWorked, int hourlyRate, double bonus)
        {
            return (hoursWorked * hourlyRate) + bonus;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            EmployeeSalaryCalculation calculator = new EmployeeSalaryCalculation();

            double salary1 = calculator.CalculateSalary(30000);
            double salary2 = calculator.CalculateSalary(40, 20);
            double salary3 = calculator.CalculateSalary(500000, 0.1, true);
            double salary4 = calculator.CalculateSalary(40, 20, 5000);

            Console.WriteLine($"Fixed Salary: {salary1}");
            Console.WriteLine($"Hourly Salary: {salary2}");
            Console.WriteLine($"Sales Salary: {salary3}");
            Console.WriteLine($"Freelancer Salary: {salary4}");
        }
    }
}



////Explanation
//This example demonstrates compile-time polymorphism, where the same method name behaves differently based on different input parameters.