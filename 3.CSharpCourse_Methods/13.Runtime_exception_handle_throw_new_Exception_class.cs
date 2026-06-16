using System;

namespace Runtime_Exception_handling_throw_new_Exception
{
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
                    //throw new NullReferenceException("");
                    throw new NullReferenceException("You are enter the wrong car model. Please check again.");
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
            //catch(NullReferenceException ex) {
            //    Console.WriteLine(ex.Message);
            //    //Console.WriteLine("You are enter the wrong car model. Please check again ");
            //}
            //catch(IndexOutOfRangeException ex)
            //{
            //    Console.WriteLine(ex.Message);
            //    Console.WriteLine("Some issue has happened while pick up the model Number. " +
            //        "Please Try again after some time ");
            //}
            
            Console.WriteLine("Show Room Timings are 10 Am to 9PM");
            Console.WriteLine("Any QuiriesCustomer Care mail : customercare@Renault.com");
          
        }
    }
    class Program
    {
        static void Main()
        {
            string brand = "renault";
            int modelnum = 10;
            Car.CarInfo(brand , modelnum);
            Console.ReadLine();
        }
    }
}
