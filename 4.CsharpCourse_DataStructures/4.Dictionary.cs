using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// A dictionary is a data structure in C# that stores key-value pairs. It's part of the System.Collections.Generic 
class Dictionary_Collection
{
    static void Main()
    {
        //Dictionary<TKey, TValue>(Key - Value Pairs)
        // Creating a dictionary with string keys and int values
        Dictionary<int, string> myBook = new Dictionary<int, string>();
        myBook.Add(1, "Introduction");
        myBook.Add(2, "Chapter 1");
        myBook.Add(3, "Chapter 2");
        myBook.Add(3, "Chapter 3");
        myBook.Add(3, "Chapter 4");
        myBook.Add(10, "Chapter 10");

        foreach (var item in myBook)
        {
            Console.WriteLine(item.Key + " : " + item.Value);
        }

        // Creating a dictionary with string keys and int values
        Dictionary<string, int> studentGrades = new Dictionary<string, int>();

        // Adding items to the dictionary
        studentGrades.Add("Alice", 90);
        studentGrades.Add("Bob", 85);
        studentGrades.Add("Charlie", 92);

        // Accessing values using keys
        Console.WriteLine("Bob's grade: " + studentGrades["Bob"]);

        // Checking if a key exists in the dictionary
        if (studentGrades.ContainsKey("David")) // /gives the true value
        {
            Console.WriteLine("David's grade: " + studentGrades["David"]);
        }
        else
        {
            Console.WriteLine("David's grade not found.");
        }

        // Iterating through the dictionary
        Console.WriteLine("\nAll student grades:");
        foreach (var student in studentGrades)
        {
            Console.WriteLine($"{student.Key}: {student.Value}");
        }

        // Modifying values
        studentGrades["Charlie"] = 95;
        Console.WriteLine("\nAfter updating Charlie's grade:");
        foreach (var student in studentGrades)
        {
            Console.WriteLine($"{student.Key}: {student.Value}");
        }

        // Removing an item
        studentGrades.Remove("Bob");
        Console.WriteLine("\nAfter removing Bob's grade:");
        foreach (var student in studentGrades)
        {
            Console.WriteLine($"{student.Key}: {student.Value}");
        }

    }

}

//-------------------------|                    |
//   Key       | value     |
//-------------|-----------|
//  Alice      | 90        |
//  Bob        | 85        |
//  Charlie    | 92        |


#region Explanation
/*Explanaiton
1. Dictionary<TKey, TValue> class is a generic collection that stores key-value pairs.
2. The key is used to access the value in the dictionary.
3. The key must be unique in the dictionary.
4. The value can be duplicated.
5. The dictionary is part of the System.Collections.Generic namespace.
6. The dictionary is a generic collection, so you need to specify the type of the key and value.
7. The dictionary is similar to a real-world dictionary where you look up a word (key) to find its meaning (value).
 */
#endregion