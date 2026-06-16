using System;

/*
Polymorphism is a fundamental concept in object-oriented programming (OOP)
that allows objects of different types to be treated as objects of the same type.

Runtime polymorphism occurs when the method to be executed
is decided at runtime based on the object type.
*/

namespace EmployeeSalarySystem_WithVirtual
{
    // Abstract base class
    class Employee
    {
        public string Name { get; set; }
        public int HoursWorked { get; set; }
        public double HourlyRate { get; set; }

        /// <summary>
        /// Abstract method - must be implemented by derived classes.
        /// Used to achieve runtime polymorphism.
        /// </summary>
        public virtual double CalculateSalary()
        {
            return HoursWorked * HourlyRate;
        }

        // Non-abstract method (shared behavior)
        public void DisplayDetails()
        {
            Console.WriteLine($"Employee Name : {Name}");
            Console.WriteLine($"Hours Worked  : {HoursWorked}");
            Console.WriteLine($"Hourly Rate   : {HourlyRate:C}");
        }
    }

    // Derived class - Permanent Employee
    class PermanentEmployee : Employee
    {
        public override double CalculateSalary()
        {
            double baseSalary = base.CalculateSalary();
            double bonus      = baseSalary * 0.10;
            return baseSalary * bonus;
        }
    }

    // Derived class - Contract Employee
    class ContractEmployee : Employee
    {
        public override double CalculateSalary()
        {
            double baseSalary = base.CalculateSalary();
            double deduction = baseSalary * 0.10; // 10% deduction
            return baseSalary - deduction;
        }
    }

    // Main Program
    class Program
    {
        static void Main()
        {
            Employee emp1 = new PermanentEmployee
            {
                Name = "Alice",
                HoursWorked = 160,
                HourlyRate = 50
            };

            Employee emp2 = new ContractEmployee
            {
                Name = "Bob",
                HoursWorked = 160,
                HourlyRate = 40
            };

            Employee[] employees = { emp1, emp2 };

            foreach (Employee emp in employees)
            {
                emp.DisplayDetails();
                Console.WriteLine($"Calculated Salary: {emp.CalculateSalary():C}");
                Console.WriteLine(new string('-', 40));
            }
        }
    }
}


#region Explanation
/*
 * Here we have created an ABSTRACT base class Employee with three properties:
 * Name, HoursWorked, and HourlyRate.
 * 
 * In the base class, we have declared an ABSTRACT method CalculateSalary().
 * This method does not contain any implementation and only defines
 * what the derived classes must do.
 * 
 * In the derived classes PermanentEmployee and ContractEmployee,
 * we have OVERRIDDEN the CalculateSalary() method and provided
 * their own salary calculation logic.
 * 
 * In the Main method, we have created objects of PermanentEmployee
 * and ContractEmployee, but stored them in Employee base class references.
 * 
 * When the CalculateSalary() method is called using the base class reference,
 * the method of the actual object type is executed at runtime.
 * 
 * This behavior is called RUNTIME POLYMORPHISM.
 * 
 * Important Points:
 * -----------------
 * 1. Abstract class cannot be instantiated.
 * 2. Abstract method does not have a body.
 * 3. Derived classes MUST override the abstract method.
 * 4. Override keyword is used to provide the implementation
 *    of the abstract method in the derived class.
 * 5. Method call is resolved at runtime based on the object type.
 * 6. Abstract classes are commonly used to implement runtime polymorphism.
 * 7. The same base class reference can point to different derived objects,
 *    and each object behaves differently for the same method call.
 */
#endregion
