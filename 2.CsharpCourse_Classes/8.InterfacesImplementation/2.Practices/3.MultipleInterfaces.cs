using System;

namespace ShoppingSystem
{

    interface ICustomer
    {
        // Method to purchase an item
        void PurchaseItem(string itemName);

        // Method to provide feedback
        void ProvideFeedback(string feedback);

        // Common method shared by both interfaces
        void GetShopDetails();
    }

    interface IMaintainance
    {
        // Method to schedule maintenance
        void ScheduleMaintainance(DateTime date);

        // Common method shared by both interfaces
        void GetShopDetails();
    }

    class Shop : ICustomer, IMaintainance
    {
        void ICustomer.GetShopDetails()
        {
            Console.WriteLine("Shop Name: ABC Electronics, Location: Main Street");
        }

        void IMaintainance.GetShopDetails()
        {
            Console.WriteLine("Shop Name: ABC Electronics, Location: Main Street");
        }
        // Implement ICustomer methods
        public void PurchaseItem(string itemName)
        {
            Console.WriteLine($"Customer purchased: {itemName}");
        }

        public void ProvideFeedback(string feedback)
        {
            Console.WriteLine($"Customer feedback: {feedback}");
        }

        // Implement IMaintainance method
        public void ScheduleMaintainance(DateTime date)
        {
            Console.WriteLine($"Shop maintenance scheduled for: {date.ToShortDateString()}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Create an instance of Shop
            IMaintainance maintainance = new Shop();
            maintainance.ScheduleMaintainance(new DateTime(2025, 3, 15));
            maintainance.GetShopDetails();


            // Create an instance of Shop
            ICustomer customer = new Shop();
            customer.PurchaseItem("Laptop");
            customer.ProvideFeedback("Good service");
            customer.GetShopDetails();

        }
    }
}
