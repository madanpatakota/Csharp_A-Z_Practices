using System;

// Parent class

namespace Family1
{
    
    class Parent
    {
        public string Character { get; set; }
        public string EyeColor { get; set; }
        public string HairColor { get; set; }

        /// <summary>
        /// Parent Charcterstics
        /// </summary>
        public void ShowParentTraits()
        {
            Console.WriteLine($"Parent's Character: {Character}");
            Console.WriteLine($"Parent's Eye Color: {EyeColor}");
            Console.WriteLine($"Parent's Hair Color: {HairColor}");
        }
    }

    // Child class
    class Child : Parent
    {
        public string Hobby { get; set; }

        /// <summary>
        /// Child Charcterstics
        /// </summary>
        public void ShowChildTraits()
        {
            Console.WriteLine($"Child's Hobby: {Hobby}");
        }
    
        public string KidSchoolName()
        {
            return "";
        }
    
    }

    // Main Program
    class Program
    {
        static void Main(string[] args)
        {
            // Create an instance of the Child class
            Child child = new Child
            {
                Character = "Kind",      // Inherited from Parent
                EyeColor = "Blue",       // Inherited from Parent
                HairColor = "Brown",     // Inherited from Parent
                Hobby = "Painting"       // Specific to Child
            };

            // Display Parent Traits (Inherited)
            Console.WriteLine("Traits Inherited from Parent:");
            child.ShowParentTraits();

            // Display Child Traits
            Console.WriteLine("\nUnique Traits of the Child:");
            child.ShowChildTraits();
        }
    }
}



#region parent-child inhertiance
/*Parent Class(Parent):
--------------------
Attributes:
    Character: Describes the personality of the parent.
    EyeColor and HairColor: Physical traits of the parent.
Method: ShowParentTraits displays these traits.


Child Class (Child):
--------------------
Inherits Character, EyeColor, and HairColor from Parent.
Adds its own attribute Hobby and method ShowChildTraits to display the hobby.


Main Program:
---------------
An instance of the Child class is created, and inherited attributes are set.
The inherited and child-specific traits are displayed using the respective methods.
*/

#endregion