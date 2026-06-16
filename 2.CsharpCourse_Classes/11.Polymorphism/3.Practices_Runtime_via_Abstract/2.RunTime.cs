using System;

/*
Polymorphism is a fundamental concept in object-oriented programming (OOP) that allows objects of different types to be treated as if they are objects of the same type.

In simple terms, polymorphism means "many shapes" and allows the same operation to behave differently based on the object or context.

There are two main types of polymorphism: compile - time polymorphism(static binding) and run-time polymorphism (dynamic binding).

Compile - time polymorphism(OrStatic Binding) : occurs when the method to be invoked is determined at compile time, typically achieved through method overloading or operator overloading (Note : Here method and return type is same but parameter is different).

Run-time polymorphism (Dynamic Binding)  : occurs when the method to be invoked is determined at runtime, typically achieved through method overriding or interface implementation.
*/

namespace EmployeeSalarySystem2
{
    // Base class
    class Employee
    {
        public string Name { get; set; }
        public int HoursWorked { get; set; }
        public double HourlyRate { get; set; }

        // Virtual method for salary calculation
        /// <summary>
        ///  Virtual method is nothing but a method that can be overridden in the derived class and useful for runtime polymorphism.
        ///  Virutal method is a method that can be overridden in the derived class.
        ///  Virtual method provides the flexibility to override the method in the derived class.
        /// </summary>
        /// <returns></returns>
        public virtual double CalculateSalary()
        {
            return HoursWorked * HourlyRate; // Default calculation
        }

        public void DisplayDetails()
        {
            Console.WriteLine($"Employee Name: {Name}");
            Console.WriteLine($"Hours Worked: {HoursWorked}");
            Console.WriteLine($"Hourly Rate: {HourlyRate:C}");
        }
    }

    // Derived class for permanent employees
    class PermanentEmployee : Employee
    {
        /// <summary>
        /// CalculateSalary method is overridden in the derived class.
        /// Here override method is used to override the base class method and provide the implementation in the derived class.
        /// </summary>
        /// <returns></returns>
        public override double CalculateSalary()
        {
            double baseSalary = HoursWorked * HourlyRate;
            double bonus = baseSalary * 0.2; // 20% bonus
            return baseSalary + bonus;
        }
    }

    // Derived class for contract employees
    class ContractEmployee : Employee
    {
        /// <summary>
        /// CalculateSalary method is overridden in the derived class.
        /// Here Oveerride method is used to override the base class method and provide the implementation in the derived class.
        /// </summary>
        /// <returns></returns>
        public override double CalculateSalary()
        {
            double baseSalary = HoursWorked * HourlyRate;
            double deductions = baseSalary * 0.1; // 10% deductions
            return baseSalary - deductions;
        }
    }

    // Main program
    class Program
    {
        static void Main(string[] args)
        {
            
            Employee employee1 = new PermanentEmployee { Name = "Alice", HoursWorked = 160, HourlyRate = 50 };
            employee1.CalculateSalary();
            Console.WriteLine($"Calculated Salary: {employee1.CalculateSalary():C}");


            Employee employee2 = new ContractEmployee { Name = "Bob", HoursWorked = 160, HourlyRate = 40 };
            employee2.CalculateSalary();
            Console.WriteLine($"Calculated Salary: {employee2.CalculateSalary():C}");

            #region Recommanded Please practice below 

            /* 
            // Create an array of Employee references

            //Employee[] employees = new Employee[]
            //{
            //    new PermanentEmployee { Name = "Alice", HoursWorked = 160, HourlyRate = 50 },
            //    new ContractEmployee { Name = "Bob", HoursWorked = 160, HourlyRate = 40 }
            //};

            //// Display salary details for each employee
            //foreach (var employee in employees)
            //{
            //    employee.DisplayDetails();
            //    Console.WriteLine($"Calculated Salary: {employee.CalculateSalary():C}");
            //    Console.WriteLine(new string('-', 30));
            //}
            */
            #endregion
        }
    }
}


#region Explanation
/*
 * Here we have created a base class Employee with three properties Name, HoursWorked, and HourlyRate.
 * 
 * And in Base class we have created a virtual method CalculateSalary() which is used to calculate the salary of the employee.
 * 
 * And in derived class PermanentEmployee and ContractEmployee we have overridden the CalculateSalary() method to provide the implementation.
 * 
 * And in Main method we have created an object of PermanentEmployee and ContractEmployee and called the CalculateSalary() method.
 * 
 * so the CalculateSalary() method of the derived class will be called at runtime based on the object type.
 * 
 * Important Points:
 * -----------------
 * 1. Virtual method is nothing but a method that can be overridden in the derived class and useful for runtime polymorphism.
 * 2. Virutal method is a method that can be overridden in the derived class.
 * 3. Virtual method provides the flexibility to override the method in the derived class.
 * 4. Override method is used to override the base class method and provide the implementation in the derived class.
 * 5. Override method is used to provide the implementation of the virtual method in the derived class.
 * 6. Override method is used to provide the implementation of the abstract method in the derived class(that we have seen in the abstract class).
 * 7. Override method is used to provide the implementation of the interface method in the derived class
 */
#endregion