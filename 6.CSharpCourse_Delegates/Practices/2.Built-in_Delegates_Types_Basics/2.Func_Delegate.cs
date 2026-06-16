using System;
using System.Collections.Generic;
using System.Linq;


namespace FuncDelegateNampespace
{

    /*
     * func delegate :  Represents a delegate that can point to a method that takes zero or more input parameters and returns a value.
     */
    internal class Program
    {
        public static void Main()
        {




            //i am taking the integer as output and return the data as output..
            Func<int, int> func1 = (int x) => {
                                                    return x + 10; 
                                              };
            
            int value = func1(10);
            Console.WriteLine("value is " + value);


            Func<int> func_1 = () => 42;
            Func<string, int> func_2 = (str) => str.Length;
            Func<int, int, int> func_3 = (x, y) => x + y;


            Func<int, int, string> func2 = (int x, int y) => { return (x + y).ToString(); };
            string value1 = func2(10, 20);

            Console.WriteLine("value1 is" + value1);


            ShoppingCart cart = new ShoppingCart();
            cart.ItemPrices.AddRange(new double[] { 10.50, 20.75, 15.25, 30.00 });
            //if you want to add multiple times at same time use AddRange method in the list.

            // Define a Func delegate to calculate total price using a lambda expression
            Func<List<double>, double> calculateTotalPrice = (items) => items.Sum();

            // Calculate total price using the Func delegate
            double totalPrice = calculateTotalPrice(cart.ItemPrices);

            // Display the total price
            Console.WriteLine($"Total price of the shopping cart: ${totalPrice}");


            Func<List<double>, double> average = (items) => items.Average();

            Func<List<double>, bool> isEqual50 = (items) => items.Contains(50);

            Func<List<double>, bool> isAllEqaulto50 = (items) => items.All(x => x == 10);

            Func<List<double>, bool> isAllGreaterthan50 = (items) => items.All(x => x > 50);

            Func<List<double>, bool> isAnyGreaterthan50 = (items) => items.Any(x => x > 10);

            Func<List<double>, List<double>> getMorethan50 = (items) => items.Where(x => x > 10).ToList();

            Func<List<double>, List<double>> getTop2Records = (items) => items.Take(2).ToList();


            /*Take your own example*/
            
            
            
            /*Check other func delegates*/


            Console.ReadLine();

        }



        public class ShoppingCart
        {
            public List<double> ItemPrices { get; set; }

            public ShoppingCart()
            {
                ItemPrices = new List<double>();
            }

            public double CalculateTotalPrice(Func<List<double>, double> totalPriceCalculator)
            {
                // Call the provided totalPriceCalculator function to calculate the total price
                return totalPriceCalculator(ItemPrices);
            }
        }






    }
}
