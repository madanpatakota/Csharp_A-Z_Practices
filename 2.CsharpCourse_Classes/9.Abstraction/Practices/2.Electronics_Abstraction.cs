using System;



# region Abstract Explanaiton

/*   1. What is the Abstraction ?
     A. Abstraction is a fundamental concept in object-oriented programming that involves hiding the complex implementation details 
        and exposing only the essential features of an object. object is nothing but feature in the csharp like class , enum , delegate , interface

        Objects of type ElectronicDevice are created, representing different electronic devices (Smartphone and Laptop).
     
        Here The ElectronicDevice class provides a common interface (PowerOn) that is implemented differently by each derived class,
        demonstrating abstraction.
*/
#endregion

namespace Electronics
{
    // Abstract class
    public abstract class ElectronicDevice
    {
        // Properties
        public string Brand { get; set; }
        public bool IsPoweredOn { get; set; }

        // Abstract method (to be implemented by derived classes) .
        // Here As per abstraction we are going to hide  PowerOn Complex Implementation details
        public abstract void PowerOn();

        // Concrete method
        public void DisplayInfo()
        {
            Console.WriteLine($"Brand: {Brand}, Power: {(IsPoweredOn ? "On" : "Off")}");
        }
    }

    // Concrete class 1
    public class Smartphone : ElectronicDevice
    {
        public string OperatingSystem { get; set; }

        // Implementation of the abstract method
        public override void PowerOn()
        {
            Console.WriteLine($"Booting up {OperatingSystem} on the smartphone");
            IsPoweredOn = true;
        }
    }

    // Concrete class 2
    public class Laptop : ElectronicDevice
    {
        public string Processor { get; set; }

        // Implementation of the abstract method
        public override void PowerOn()
        {
            Console.WriteLine($"Booting up {Processor} processor on the laptop");
            IsPoweredOn = true;
        }
    }

    static class ElectronicDeviceExecutionProgram
    {
        static void Main()
        {
            // Using abstraction to create instances of electronic devices
            ElectronicDevice smartphoneElectronicDevice = new Smartphone
            {
                Brand = "Samsung",
                OperatingSystem = "Android"
            };

            ElectronicDevice laptopElectronicDevice = new Laptop
            {
                Brand = "Dell",
                Processor = "Intel Core i7"
            };

            // Calling methods on abstract class reference
            smartphoneElectronicDevice.DisplayInfo();
            smartphoneElectronicDevice.PowerOn();

            /* Here if you mouse over or if you go to defination of the PowerOn it will point out the Electronic Device. and here we are hiding the 
               Implemenation what we did
            */


            laptopElectronicDevice.DisplayInfo();
            laptopElectronicDevice.PowerOn();


            /* Here if you mouse over or if you go to defination of the PowerOn it will point out the Electronic Device. and here we are hiding the 
               Implemenation what we did
            */

        }
    }

}


/*Explanation about the program with heading and subheadings
/*Explanation about the program with heading and subheadings
 * 
 * ### Explanation of the Program
 * 
 * #### Abstraction in Object-Oriented Programming
 * Abstraction is a fundamental concept in object-oriented programming that involves hiding the complex implementation details and exposing only the essential features of an object. This helps in reducing complexity and allows the programmer to focus on interactions at a higher level.
 * 
 * #### Abstract Class: `ElectronicDevice`
 * An abstract class is a class that cannot be instantiated directly. It serves as a template for other classes to derive from. In this program, `ElectronicDevice` is an abstract class with the following characteristics:
 * - **Properties**: `Brand` and `IsPoweredOn`.
 * - **Abstract Method**: `PowerOn()`, which must be implemented by derived classes.
 * - **Concrete Method**: `DisplayInfo()`, which provides a common implementation for displaying device information.
 * 
 * #### Concrete Class: `Smartphone`
 * `Smartphone` is a concrete class derived from `ElectronicDevice`. It includes:
 * - **Property**: `OperatingSystem`.
 * - **Implementation of Abstract Method**: `PowerOn()`, which provides specific behavior for powering on a smartphone.
 * 
 * #### Concrete Class: `Laptop`
 * `Laptop` is another concrete class derived from `ElectronicDevice`. It includes:
 * - **Property**: `Processor`.
 * - **Implementation of Abstract Method**: `PowerOn()`, which provides specific behavior for powering on a laptop.
 * 
 * #### Main Program: `ElectronicDeviceExecutionProgram`
 * The `Main` method demonstrates the use of abstraction by creating instances of `Smartphone` and `Laptop` and interacting with them through the `ElectronicDevice` reference:
 * - **Creating Instances**: Instances of `Smartphone` and `Laptop` are created with specific properties.
 * - **Calling Methods**: The `DisplayInfo()` and `PowerOn()` methods are called on these instances, demonstrating how the abstract method `PowerOn()` is implemented differently in each derived class.
 * 
 * #### Key Points
 * - **Abstraction**: The program hides the complex implementation details of the `PowerOn()` method and exposes a simple interface for powering on devices.
 * - **Polymorphism**: The `PowerOn()` method is overridden in derived classes, allowing different behaviors for different types of electronic devices.
 * - **Code Reusability**: The abstract class `ElectronicDevice` provides a common structure that can be reused by different types of electronic devices.
 * 
 * This program effectively demonstrates the concept of abstraction in C# by using abstract classes and methods to define a common interface for different types of electronic devices.
 */


/* Abstraction class 
 * -----------------
 * An abstract class is a class that cannot be instantiated directly. It serves as a template for other classes to derive from.
 * It may contain abstract methods, which are methods without an implementation, as well as regular methods with implementations.
 * It may contain abstract methods, which are methods without an implementation, as well as regular methods with implementations.
 * An  class is a class that can be instantiated. It serves as a template for other classes to derive from.
 * Example use cases include defining a base class for a hierarchy of related classes or creating contracts for plugin architectures.
 
 
 Regular Class :
 --------------
     *A regular class is a class that can be instantiated directly using the new keyword.
     *It may contain fields, properties, methods, constructors, events, and other members.
     *Regular classes can serve as standalone entities or as base classes for inheritance.
     *Instances of regular classes can be created to represent concrete objects or entities in your application.
     *Regular classes are used to encapsulate data and behavior related to a specific concept or entity in your application.
 */