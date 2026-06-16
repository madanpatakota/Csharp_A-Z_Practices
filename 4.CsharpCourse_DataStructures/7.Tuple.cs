using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace CsharpCourse_DataStructures
{

    public class TupleExample
    {

        static int getProductID()
        {
            return 101;
        }

        static string getProductName()
        {
            return "Wireless Mouse";
        }

        static double getProductPrice()
        {
            return 1299.99;
        }

        static (int id, string name, double price) GetProductDetails()  //Tuple return type
        {
            return (101, "Wireless Mouse", 1299.99); //→ Tuple value
        }

        static void Main()
        {
            //int ProductId = getProductID();
            //Console.WriteLine(ProductId);

            //string ProductName = getProductName();
            //Console.WriteLine(ProductName);

            //double productPrice = getProductPrice();
            //Console.WriteLine(productPrice);

            (int productID, string productName, double ProductPrice) = GetProductDetails(); //Tuple deconstruction
            //Tuple deconstruction means breaking a tuple into separate variables.
            Console.WriteLine($"ProductID: {productID}, ProductName: {productName}, ProductPrice: {ProductPrice}");

            // Creating a ValueTuple with named fields
            (int id, string name, bool isActive) person1 = (46, "Madan", true);  // Here person 

            // Accessing elements by name
            Console.WriteLine($"Name: {person1.name}, Age: {person1.id}, Active: {person1.isActive}");



            //// Creating a Tuple using System.Tuple
            /// Here Person Item1 and Item2 and Item3
            /// Explicit syntax
            Tuple<int, string, bool> person2 = new Tuple<int, string, bool>(46, "Madan", true);
            // Accessing elements using Item1, Item2, etc.
            Console.WriteLine($"Name: {person2.Item2}, Age: {person2.Item1}, Active: {person2.Item3}");


            //You can assign to the value by var also by implicit syntax

            //Keep in mind compiler infers that this value has desinged by tuple
            var studentReport = ("John Doe", 450, 'A');
            Console.WriteLine($"Student: {studentReport.Item1}, Total Marks: {studentReport.Item2}, Grade: {studentReport.Item3}");
            //Var Please watch video on C#Introduction Chapter.

            Console.WriteLine(studentReport.GetType());


            GetProductDetails();


            //Gets the location latitude and longitude values.
            var location = (latitude: 12.9716, longitude: 77.5946);
            Console.WriteLine($"Latitude: {location.latitude}, Longitude: {location.longitude}");
        }
    }
}


/*
Key Points:
    1.A Tuple in C# can hold multiple values in a single unit..
    2.The values inside can be of different types (e.g., int, string, bool)
    3.Fixed-size: The number of values in a Tuple is determined when it’s created.
    4.It’s commonly used to return multiple values from methods.
    5.Elements can be accessed using default names (Item1, Item2) or custom names
    6.They are useful for temporary data grouping without creating new classes.
    7.
*/


