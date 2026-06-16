using System;
using System.Collections.Generic;



class HashSet_Collections
{
    //HashSet<T> here T is a Type can be anything. For example if you are using a class that implements Hash or similar then you should implement Hash instead  of using HashSet and
    //you can use HashSet<T> for that. 

    //As of now i am using the String as a type.
    static void Main()
    {
        // Creating a HashSet of strings
        HashSet<string> userNames = new HashSet<string>();  

        // Adding items to the HashSet
        userNames.Add("Alice");
        userNames.Add("Bob");
        userNames.Add("Charlie");

        // Adding a duplicate item (will not be added as HashSets only store unique items)
        userNames.Add("Bob");

        // Checking if an item exists in the HashSet
        Console.WriteLine("Is 'Alice' in the HashSet? " + userNames.Contains("Alice"));

        // Iterating through the HashSet
        Console.WriteLine("\nAll unique names in the HashSet:");
        foreach (var name in userNames)
        {
            Console.WriteLine(name);
        }

        // Removing an item
        userNames.Remove("Bob");

        // Checking if an item exists after removal
        Console.WriteLine("\nIs 'Bob' in the HashSet after removal? " + userNames.Contains("Bob"));

        Console.ReadLine();
    }
}
/* keypoints:
   ----------
 * No duplicates allowed: A HashSet automatically prevents duplicate values, ensuring all elements are unique.
 * Unordered collection: Elements are stored without any specific order, unlike lists or arrays.
 * 
 */