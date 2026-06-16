using System;
using System.Security.Policy;

/*
 1. What is the Abstraction ?
    A. Abstraction is a fundamental concept in object-oriented programming that involves hiding the complex implementation details 
    and exposing only the essential features of an object. object is nothing but feature in the csharp like class , enum , delegate , interface

    Objects of type ElectronicDevice are created, representing different electronic devices (Smartphone and Laptop).


2. What is the Abstraction class 
-----------------
Abstract Methods: Methods without a body, which must be implemented by derived classes.
Concrete Methods: Methods with a body, which can be used directly or overridden by derived classes.


3. What is diff between abstract method and  Override Methods?
----------------------------------------------------------------
Override methods are methods that are declared in a base class and then redefined in a derived class.
and Abstract methods are methods that are declared in a base class, but not defined in that class


Key Points:
====================
Purpose:
--------
To provide a common structure (properties, methods) for related classes while enforcing certain methods to be implemented.

Partial Implementation:
-----------------------
Abstract classes can have both implemented (concrete) and unimplemented (abstract) methods.

Inheritance:
------------
Abstract classes are meant to be inherited, allowing child classes to provide specific implementations for abstract methods.

Cannot Instantiate:
-------------------
You cannot create an object directly from an abstract class.
 */

namespace VehicleConfigurationSystem
{
    // Abstract class (Focus on Essentials)
    abstract class Vehicle
    {
        public string FuelType { get; set; }
        public int Capacity { get; set; }

       

        // Abstract method: Start the vehicle (what it does)(Focus on Question)
        // Abstract method defining the vehicle's start functionality (To be implemented by derived classes)
        public abstract void Start();

        // Abstract method: Engine functionality (what it does)(Focus on Question)
        // Abstract method defining the vehicle's Engine functionality (To be implemented by derived classes)
        public abstract void Engine();

        // Concrete method: Show basic details (shared across all vehicles)
        public void ShowDetails()
        {
            Console.WriteLine($"Fuel Type: {FuelType}");
            Console.WriteLine($"Capacity: {Capacity} passengers");
        }
    }

    // Derived class 1: Car
    class Car : Vehicle
    {

        /// <summary>
        /// Start the car with a key ignition (How it does) 
        /// </summary>
        public override void Start()
        {
            Console.WriteLine("Car is starting with a key ignition.");
        }

        /// <summary>
        ///  Engine functionality of the car (How it does) 
        /// </summary>
        public override void Engine()
        {
            Console.WriteLine("Car engine is a 4-cylinder petrol engine.");
        }
    }

    // Derived class 2: Bike
    class Bike : Vehicle
    {
        /// <summary>
        /// Start the bike with a self-start or kick-start (How it does)
        /// </summary>
        public override void Start()
        {
            Console.WriteLine("Bike is starting with a self-start or kick-start.");
        }


        /// <summary>
        /// Engine functionality of the bike (How it does)
        /// </summary>

        public override void Engine()
        {
            Console.WriteLine("Bike engine is a 2-stroke diesel engine.");
        }
    }

    // Main Program
    class Program
    {
        static void Main()
        {
            // Real-Life Example 1: Driving a Car
            Vehicle car = new Car
            {
                FuelType = "Petrol",
                Capacity = 5
            };
            Console.WriteLine("Car Details:");
            car.ShowDetails();  // Focus on essentials (high-level details)
            car.Start();        // What it does, not how it does it
            car.Engine();       // Engine-specific details
            Console.WriteLine();

            // Real-Life Example 2: Using a Bike
            Vehicle bike = new Bike
            {
                FuelType = "Diesel",
                Capacity = 2
            };
            Console.WriteLine("Bike Details:");
            bike.ShowDetails();  // Focus on essentials (high-level details)
            bike.Start();        // What it does, not how it does it
            bike.Engine();       // Engine-specific details
        }
    }
}