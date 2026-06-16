using System;

namespace TypeParameter_InType
{
    class EmployeeDemo
    {
        static void Main()
        {
            // Variables must be initialized before passing
            int employeeId = 101;
            bool isActive = true;
            string employeeName = "Ravi";

            // Passing variables using in keyword (read-only)
            DisplayEmployeeDetails(in employeeId, in isActive, in employeeName);

            // Values remain unchanged
            Console.WriteLine("After in method call:");
            Console.WriteLine($"Employee Id   : {employeeId}");
            Console.WriteLine($"Is Active     : {isActive}");
            Console.WriteLine($"Employee Name : {employeeName}");
        }

        // ---------------- IN METHOD ----------------
        static void DisplayEmployeeDetails(in int empId, in bool status, in string name)
        {
            // Read-only access allowed
            Console.WriteLine("Inside Method:");
            Console.WriteLine($"Employee Id   : {empId}");
            Console.WriteLine($"Is Active     : {status}");
            Console.WriteLine($"Employee Name : {name}");

            // ❌ Not allowed (compile-time error)
            // empId = 200;
        }
    }
}


#region

//The in parameter is used to pass a variable by reference as read-only.
//The variable must be initialized before passing, and the method cannot modify its value.
//in is mainly used for performance and safety, especially when passing large objects that should not be changed.



//ref → modify existing data

//out → return data

//in → read-only access
#endregion

