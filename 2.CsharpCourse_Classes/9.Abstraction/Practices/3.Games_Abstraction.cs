using System;
#region Abstract Explanaiton

/*   1. What is the Abstraction ?
     A. Abstraction is a fundamental concept in object-oriented programming that involves hiding the complex implementation details 
        and exposing only the essential features of an object. object is nothing but feature in the csharp like class , enum , delegate , interface

        Objects of type ElectronicDevice are created, representing different electronic devices (Smartphone and Laptop).


2. What is the Abstraction class 
-----------------
Abstract Methods: Methods without a body, which must be implemented by derived classes.
Concrete Methods: Methods with a body, which can be used directly or overridden by derived classes.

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

#endregion


namespace Games
{
    // Abstract class (Common Interface)
    public abstract class Character
    {
        public string Name { get; set; }  // Public property (Showing)
        public int Health { get; set; }  // Public property (Showing)
        public int AttackPower { get; set; }  // Public property (Showing)

        // Abstract method for Attack (Interface)
        public abstract void Attack(string target); // Public method (Showing)
    }

    // Concrete class: Warrior
    public class Warrior : Character
    {
        // Implementation of Attack (Hiding logic)
        public override void Attack(string target)
        {
            Console.WriteLine($"{Name} swings a mighty sword at {target}, dealing {AttackPower} damage!");
            // Hidden: Complex logic like calculating damage, applying effects, etc.
        }
    }

    // Concrete class: Mage
    public class Mage : Character
    {
        // Implementation of Attack (Hiding logic)
        public override void Attack(string target)
        {
            Console.WriteLine($"{Name} casts a fireball at {target}, dealing {AttackPower} damage!");
            // Hidden: Complex logic like range calculation, visual effects, etc.
        }
    }

    // Program Execution
    class Program
    {
        static void Main(string[] args)
        {
            // Create instances of characters (Showing only the interface)
            Character warrior = new Warrior { Name = "Conan", Health = 100, AttackPower = 20 };
            Character mage = new Mage { Name = "Merlin", Health = 80, AttackPower = 30 };

            // Perform actions (Public interface)
            warrior.Attack("Merlin"); // Output: Conan swings a mighty sword at Merlin, dealing 20 damage!
            mage.Attack("Conan");    // Output: Merlin casts a fireball at Conan, dealing 30 damage!
        }
    }
}

/*
 * Explanation of the Program:
 *===========================
 * Abstract Class: Character
 * -------------------------
 * - Acts as the blueprint.
 * - Shows essential features (Name, Health, AttackPower, and Attack()).
 * 
 * Derived Classes: Warrior and Mage
 * ---------------------------------
 * - Implements the Attack() method differently.
 * - Hides the complex details of how the attack works internally.
 * 
 * Main Program:
 * -------------
 * - Focuses only on the essential features:
 *   - Creating characters (Warrior and Mage).
 *   - Using the Attack() method.
 * - Hides unnecessary internal details about how the characters execute their specific attacks.
 */
