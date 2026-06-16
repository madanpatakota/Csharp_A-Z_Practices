using System;

namespace Runtime_Exception_handling
{
    class Car
    {
        public static void CarInfo(string brandName, int ModelNum)
        {
            Console.WriteLine("Welcome to Renault Show Room");                   
            string CarBrand = brandName.ToUpper();
                                //0      //1
            string[] models = { "KWID", "DUSTOR" };  // Only 2 elements available.
            string modelName = models[ModelNum];
            if (CarBrand == "RENAULT" && modelName == "KWID")
            {
                Console.WriteLine($"Price around 7 Lacs");
            }
            else
            {
                Console.WriteLine("Price is not availble as of now.");
            }
            
            Console.WriteLine("Show Room Timings are 10 Am to 9PM");
            Console.WriteLine("Any QuiriesCustomer Care mail : customercare@Renault.com");
        }
    }
    class Program
    {
        static void Main()
        {
            string brand = "renault";
            int modelnum = 1;
            Car.CarInfo(brand , modelnum);
            Console.ReadLine();
        }
    }
}
