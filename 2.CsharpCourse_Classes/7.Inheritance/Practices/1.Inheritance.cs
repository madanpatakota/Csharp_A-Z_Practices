using System;
using System.Data;
using System.Security.Claims;

namespace VehicleSystem
{

    /*
         * What is Inheritance?
         * --------------------
         * Inheritance is a key feature of object-oriented programming (OOP) that allows a class (known as the derived class or subclass) to inherit properties and behaviors from another class (known as the base class or superclass). The derived class can then extend or modify the functionality of the base class while inheriting its characteristics.
         *
         * Points to remember:
         * -------------------
         * 1. Base Class (Superclass):
         *    ------------------------
         *    The base class is the class whose properties and behaviors are inherited by the derived class. It serves as a template or blueprint for creating derived classes.
         *
         * 2. Derived Class (Subclass):
         *    -------------------------
         *    The derived class is the class that inherits properties and behaviors from the base class. It can add additional members, override base class members, or introduce new functionality.
         */

    // Base class (Parent)
    class Vehicle
    {
        public void Start()
        {
            Console.WriteLine("Vehicle is starting...");
        }
    }

    // Derived class (Child)
    class Car : Vehicle
    {
        public void Drive()
        {
            Console.WriteLine("Car is driving...");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Car myCar = new Car();

            // Call methods from both base and derived classes
            myCar.Start(); // Inherited from Vehicle
            myCar.Drive(); // Defined in Car
        }
    }
}


/*

Inheritance(Class - to - Class):
-------------------------------
The Car class inherits the Start method from the Vehicle class.
The Car class can reuse and extend the functionality of the Vehicle class.
*/