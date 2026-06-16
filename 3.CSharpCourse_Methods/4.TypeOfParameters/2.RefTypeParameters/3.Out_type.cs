using System;

namespace TypeParameter_OutTypes
{
    class Student
    {
        /// <summary>
        /// Application entry point
        /// </summary>
        static void Main()
        {
            // Variables declared without initialization
            int employeeId ;
            bool isActive;
            string employeeName;

            // Passing variables using out keyword
            // Method is responsible for assigning values
            GetEmployeeDetails(out employeeId, out isActive, out employeeName);

            // Values are assigned inside the method
            Console.WriteLine("Inside Main Method (After out call):");
            Console.WriteLine($"Employee Id   : {employeeId}");
            Console.WriteLine($"Is Active     : {isActive}");
            Console.WriteLine($"Employee Name : {employeeName}");
        }

        /// <summary>
        /// Method demonstrating OUT PARAMETERS
        /// </summary>
        static void GetEmployeeDetails(out int empId, out bool status, out string name)
        {
            // Mandatory assignment for out parameters
            empId = 300;
            status = true;
            name = "Kumar";

            Console.WriteLine("Inside Method:");
            Console.WriteLine($"Employee Id   : {empId}");
            Console.WriteLine($"Is Active     : {status}");
            Console.WriteLine($"Employee Name : {name}");
        }
    }
}


#region Explnation

//In this example, the out keyword is used to return multiple values from a method.
//Unlike ref, variables passed using out do not need to be initialized before calling the method.
//The method must assign values to all out parameters before returning.

//The out parameter is mainly used to send data back to the caller, such as fetching employee details, returning results with status, or using TryParse methods.
//Both the method call and method definition must use the out keyword.

#endregion