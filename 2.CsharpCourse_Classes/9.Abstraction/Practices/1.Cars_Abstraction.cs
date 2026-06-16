using System;

namespace AbstractionExample
{
    // Abstract class (Common Interface for Cars)
    public abstract class Car
    {
        public string Brand { get; set; }  // Public property (Showing)
        public string Model { get; set; }  // Public property (Showing)

        // Abstract method to start the car
        public abstract void StartEngine(); // Public method (Showing)

        // Abstract method to apply brakes
        public abstract void ApplyBrakes(); // Public method (Showing)
    }

    // Concrete class: Sedan
    public class Sedan : Car
    {
        // Implementation of StartEngine (Hiding logic)
        public override void StartEngine()
        {
            Console.WriteLine($"{Brand} {Model} starts with a key ignition.");
            // Hidden: Complex logic for starting the engine
        }

        // Implementation of ApplyBrakes (Hiding logic)
        public override void ApplyBrakes()
        {
            Console.WriteLine($"{Brand} {Model} applies hydraulic brakes.");
            // Hidden: Complex logic for brake mechanics
        }
    }

    // Concrete class: SUV
    public class SUV : Car
    {
        // Implementation of StartEngine (Hiding logic)
        public override void StartEngine()
        {
            Console.WriteLine($"{Brand} {Model} starts with a push-button start.");
            // Hidden: Complex logic for starting the engine
        }

        // Implementation of ApplyBrakes (Hiding logic)
        public override void ApplyBrakes()
        {
            Console.WriteLine($"{Brand} {Model} applies electronic braking system.");
            // Hidden: Complex logic for brake mechanics
        }
    }

    // Program Execution
    class Program
    {
        static void Main(string[] args)
        {
            // Create instances of cars (Showing only the interface)
            Car sedan = new Sedan { Brand = "Toyota", Model = "Corolla" };
            Car suv = new SUV { Brand = "Jeep", Model = "Wrangler" };

            // Perform actions (Public interface)
            sedan.StartEngine(); // Output: Toyota Corolla starts with a key ignition.
            sedan.ApplyBrakes(); // Output: Toyota Corolla applies hydraulic brakes.

            suv.StartEngine();    // Output: Jeep Wrangler starts with a push-button start.
            suv.ApplyBrakes();    // Output: Jeep Wrangler applies electronic braking system.
        }
    }
}


/*
 * Explanation of the Program:
 * 
 * Abstract Class: Car
 * -------------------
 * Defines the common interface for all cars.
 * Essential features like StartEngine() and ApplyBrakes() are declared as abstract, ensuring every car model provides its specific implementation.
 * 
 * Concrete Classes: Sedan and SUV
 * -------------------------------
 * Sedan implements starting the engine with a key ignition and using hydraulic brakes.
 * SUV implements starting the engine with a push-button and using an electronic braking system.
 * The internal logic of how these features work is hidden.
 * 
 * Main Program:
 * -------------
 * Focuses on using the common interface (Car) to interact with different types of cars (Sedan and SUV).
 * You only care about starting the engine and applying brakes, without worrying about the underlying complexity.
 */