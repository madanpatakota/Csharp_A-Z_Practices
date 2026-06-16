using System;

namespace TypeParameter_ValueTypes
{
    class Employee
    {
        /// <summary>
        /// Application entry point
        /// </summary>
        static void Main()
        {
            // Employee details (value type parameters)
            int employeeId = 101;
            bool isActive = false;
            string employeeName = "Ravi";

            // Passing value type parameters to the method
            // Only copies of these values are passed
            UpdateEmployeeDetails(employeeId, isActive, employeeName);

            // Original values remain unchanged
            Console.WriteLine("Outside of  Method:");
            Console.WriteLine($"Employee Id   : {employeeId}");
            Console.WriteLine($"Is Active     : {isActive}");
            Console.WriteLine($"Employee Name : {employeeName}");
        }

        /// <summary>
        /// Method demonstrating VALUE TYPE PARAMETERS
        /// </summary>
        /// <param name="empId">Employee Id</param>
        /// <param name="status">Employee status</param>
        /// <param name="name">Employee name</param>
        static void UpdateEmployeeDetails(int empId, bool status, string name)
        {
            // Changes are applied only to local copies
            empId = 200;
            status = true;
            name = "John";

            // These changes do NOT affect the original variables
            Console.WriteLine("Inside Method:");
            Console.WriteLine($"Employee Id   : {empId}");
            Console.WriteLine($"Is Active     : {status}");
            Console.WriteLine($"Employee Name : {name}");
        }
    }
}
