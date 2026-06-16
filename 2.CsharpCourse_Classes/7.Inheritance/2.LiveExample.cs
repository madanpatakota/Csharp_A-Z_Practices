using System;


namespace Family2
{
    // Parent class
    class Parent
    {
        public string Name { get; set; }

        public Parent(string name)
        {
            Name = name;
        }

        public void ShowParentMessage()
        {
            Console.WriteLine($"Hello, I am {Name}, the parent.");
        }
    }

    // Child class
    class Child : Parent
    {
        public int Age { get; set; }

        //Here base is for calling the Parent class constructor and pass the name to the Parent class
        public Child(string name, int age) : base(name) // Call the Parent constructor
        {
            Age = age;
        }

        public void ShowChildMessage()
        {
            Console.WriteLine($"Hello, I am {Name}, the child, and I am {Age} years old.");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Create a Child object
            Child child = new Child("Bob", 10);
            child.ShowParentMessage(); // Inherited from Parent
            child.ShowChildMessage(); // Defined in Child

            // Create a Parent object
            Parent parent = new Parent("Alice");
            parent.ShowParentMessage();
            Console.WriteLine();
        }
    }
}

#region Explanation 
/* Explanation
Parent Class (Parent):
--------------------
Represents the parent entity.
Has a property Name and a method ShowMessage to display the parent's message.

Child Class (Child):
--------------------
Inherits from the Parent class.
Adds its own property Age and a method ShowChildMessage to display additional child-specific information.
Uses the base keyword to call the parent's constructor and initialize the Name.

Program Class:
--------------
Creates objects for both the Parent and Child classes.
Demonstrates method reuse through inheritance.
 */
#endregion

#region Key Concepts
/*
 * Inheritance:
 * ------------
The Child class reuses the ShowMessage method from the Parent class.

 * Extension:
 * ----------
The Child class adds its own method and property, enhancing the functionality of the Parent class.
 */
#endregion
