using System;

namespace Runtime_Exception_handling_Custom_exception
{
    class CarException : Exception
    {
        //public CarException() : base()
        //{
        //}
        public CarException(string message) : base(message)
        {
        }
    }
    class Car
    {
        public static void CarInfo(string brandName, int ModelNum)
        {
            Console.WriteLine("Welcome to Renault Show Room");

            string CarBrand;
            try
            {
                CarBrand = brandName.ToUpper();
                if (CarBrand == null || CarBrand == "")
                {
                    throw new NullReferenceException("You are enter the wrong car model. Please check again.");
                }

                if (CarBrand != "RENAULT")
                {
                    //throw new CarException("");
                    throw new CarException("You have not entered the 'RENAULT' brand. Please verify once.");
                }

                string[] models = { "KWID", "DUSTOR" };  // Only 2 elements available.

                if (models[ModelNum] == null)
                {
                    throw new IndexOutOfRangeException();
                }

                string modelName = models[ModelNum];

                if (CarBrand == "RENAULT" && modelName == "KWID")
                {
                    Console.WriteLine($"Price is : 5 Lacs");
                }
                else
                {
                    Console.WriteLine("Price List is not availble. We will connect Soon");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            Console.WriteLine("Show Room Timings are 10 Am to 9PM");
            Console.WriteLine("Any QuiriesCustomer Care mail : customercare@Renault.com");

        }
    }
    class Program
    {
        static void Main()
        {
            string brand = "ABC"; // abc
            int modelnum = 10;
            Car.CarInfo(brand, modelnum);
            Console.ReadLine();
        }
    }






}
