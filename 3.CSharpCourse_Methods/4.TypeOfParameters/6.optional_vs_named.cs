using System;

namespace OptionalParameter_Example
{
    class OrderService
    {
        static void Main()
        {
            // Existing calls
            PlaceOrder("Ravi", "Laptop");
            PlaceOrder("Kumar", "Mobile", deliveryType: "Express", isGiftWrap: true);

            // Additional calls from Main
            PlaceOrder("Suresh", "Headphones", isGiftWrap: true);
            PlaceOrder("Anita", "Tablet", deliveryType: "Same Day");

        }

        static void PlaceOrder(
            string customerName,
            string productName,
            string deliveryType = "Standard",
            bool isGiftWrap = false)
        {
            Console.WriteLine($"Customer Name : {customerName}");
            Console.WriteLine($"Product Name  : {productName}");
            Console.WriteLine($"Delivery Type : {deliveryType}");
            Console.WriteLine($"Gift Wrap     : {isGiftWrap}");
            Console.WriteLine("Order placed successfully\n");
        }
    }
}
