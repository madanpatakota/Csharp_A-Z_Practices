using InterfaceInitilizationStage;
using MultipleIntterfaceInitStage;
using System;

    namespace MultipleIntterfaceInitStage
    {
        // Class implementing the interface
        public class Car : IVehicleService
        {
            public string vehicleName { get; private set; } = "Madan";

            // Implementation of the Start method from the IVehicle interface
            public void Start()
            {
                this.vehicleName = "MOhan";
                Console.WriteLine("Car is starting.");
            }

            // Implementation of the Stop method from the IVehicle interface
            public void Stop()
            {
                Console.WriteLine("Car is stopping.");
            }

            // Focus here . Just i have added Additional method specific to the Car class
            public void Accelerate()
            {
                Console.WriteLine("Car is accelerating.");
            }
        }

        // Another class implementing the interface
        public class Motorcycle : IVehicleService
        {
            public string vehicleName => throw new NotImplementedException();

            // Implementation of the Start method from the IVehicle interface
            public void Start()
            {
                Console.WriteLine("Motorcycle is starting.");
            }

            // Implementation of the Stop method from the IVehicle interface
            public void Stop()
            {
                Console.WriteLine("Motorcycle is stopping.");
            }

            // Additional method specific to the Motorcycle class
            public void Wheelie()
            {
                Console.WriteLine("Motorcycle is doing a wheelie.");
            }
        }

        class Program
        {
            static void Main()
            {
                // Creating instances of classes that implement the IVehicle interface
                IVehicleService car = new Car();
                IVehicleService motorcycle = new Motorcycle();

                // Calling methods defined in the interface
                car.Start();
                car.Stop();

                motorcycle.Start();
                motorcycle.Stop();

                //The way how we called the members from the class
                Car objCar = new Car();
                objCar.Start(); //Taking the direct reference of the car without depdends on the interface

                // Casting to specific classes to access class-specific methods
                //((Car)car).Start();
                //((Car)car).Accelerate();
                //((Motorcycle)motorcycle).Wheelie();
            }
        }
    }

    // Another class implementing the interface
    public class Motorcycle : IVehicleService
    {
        public string vehicleName => throw new NotImplementedException();

        // Implementation of the Start method from the IVehicle interface
        public void Start()
        {
            Console.WriteLine("Motorcycle is starting.");
        }

        // Implementation of the Stop method from the IVehicle interface
        public void Stop()
        {
            Console.WriteLine("Motorcycle is stopping.");
        }

        // Additional method specific to the Motorcycle class
        public void Wheelie()
        {
            Console.WriteLine("Motorcycle is doing a wheelie.");
        }
    }

    class Program
    {
        static void Main()
        {
            // Creating instances of classes that implement the IVehicle interface
            IVehicleService car = new Car();
            IVehicleService motorcycle = new Motorcycle();

            // Calling methods defined in the interface
            car.Start();
            car.Stop();

            motorcycle.Start();
            motorcycle.Stop();


            //The way how we called the members from the class
            Car objCar = new Car();
            objCar.Start(); //Taking the direct reference of the car without depdends on the interface


            /* Advanced concept no need explain*/
            /*
             Another way you can call the member of the class like below
             ---------------------------------------------------------------
             Attempting to call class-specific methods (won't work without casting)
             car.Accelerate();  // Error: 'IVehicle' does not contain a definition for 'Accelerate'
             motorcycle.Wheelie();  // Error: 'IVehicle' does not contain a definition for 'Wheelie'
            */

            // Casting to specific classes to access class-specific methods
            
            //((Car)car).Start();
            //((Car)car).Accelerate();
            //((Motorcycle)motorcycle).Wheelie();

        }
    }



#region Explanation of casting here
/*The second line car.Start(); invokes the Start() method defined in the IVehicle interface on the car object, assuming IVehicle declares such a method.

The third line ((Car)car).Accelerate(); casts the car object from the IVehicle interface type to the Car class type and then calls the Accelerate() method specific to the Car class.

This casting allows access to Car-specific methods, but it requires caution as it may lead to runtime errors if car is not actually a Car instance.

Consider using safer approaches like type checking or implementing the desired functionality within the interface itself to avoid such issues.

 */
#endregion
