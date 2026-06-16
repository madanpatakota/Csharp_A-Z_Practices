using Microsoft.SqlServer.Server;
using System;
using System.Security.Cryptography;
using System.Security.Policy;
using System.Xml.Linq;

namespace OptionalParameter_Example
{
    class NotificationService
    {
        static void Main()
        {
            // Calling method without optional parameter
            SendNotification("Ravi");

            // Calling method with optional parameter
            SendNotification("Kumar", "High");

            // Calling optional parameter methods
            GenerateInvoice(1001);
            GenerateInvoice(1002, 10);

            BookTicket("Ravi");
            BookTicket("Kumar", "Window", true);
        }

        // Optional parameter with default value
        static void SendNotification(string userName, string priority = "Normal")
        {
            Console.WriteLine($"User Name : {userName}");
            Console.WriteLine($"Priority  : {priority}");
            Console.WriteLine("Notification sent\n");
        }

        // Optional parameter example
        static void GenerateInvoice(int invoiceId, double discountPercentage = 0)
        {
            Console.WriteLine($"Invoice Id : {invoiceId}");
            Console.WriteLine($"Discount   : {discountPercentage}%");
            Console.WriteLine("Invoice generated\n");
        }

        // Optional parameter example
        static void BookTicket(string passengerName, string seatType = "Regular", bool isMealRequired = false)
        {
            Console.WriteLine($"Passenger Name : {passengerName}");
            Console.WriteLine($"Seat Type      : {seatType}");
            Console.WriteLine($"Meal Required  : {isMealRequired}");
            Console.WriteLine("Ticket booked\n");
        }
    }
}



#region explanation
//In this program, optional parameters are used to make method calls flexible.An optional parameter has a default value, so the caller does not need to pass that argument every time. If the value is not provided, the method automatically uses the default one.

//In the SendNotification method, the priority parameter is optional and defaults to "Normal". When only the user name is passed, the notification is sent with normal priority, and when the priority is passed explicitly, that value is used.

//The GenerateInvoice and BookTicket methods also use optional parameters to handle real-time scenarios where inputs like discount, seat type, or meal requirement may or may not be provided.This approach reduces multiple method overloads and keeps the code clean, readable, and easy to maintain.

#endregion