using System;
using System.Collections;
using System.Collections.Generic;

class Arrays_ArrayLists_Collections
{
    static void Main()
    {
        /*
         * 
        Arrays
          1.Arrays are not type - safe.They can store elements of any data type, and you must manually handle type checking at runtime.
          2.Arrays have a fixed size,
          3.Elements in arrays are required to be of the same data type

        ArrayList
           1.ArrayLists are also not type-safe.They can store elements of any type, and you need to explicitly cast elements when retrieving them, which can lead to runtime type-related errors.
           2.ArrayLists are dynamic in size
           3.ArrayLists can store elements of different data types.
        */

        int[] ints = new int[] { 1, 2, 3 };
        //ints[3] = 5; Here ints supports upto 2 index. below gives the index of range exception
        //ints[1] = "Madan";  Here ints supports only number

        Console.WriteLine(ints);
        ArrayList arraylistints = new ArrayList { 1, 2, 3 }; // At Init process 3 values are added here.

        arraylistints[0] = "Madan";

        // Here ints supports upto 2 index. below gives the index of range exception.
        //arraylistints[3] = 5;  // Here you cannot add the value alt index 3 you will receive the exception due out of range exception.
        arraylistints.Add("John");

        Console.WriteLine(arraylistints);

        ArrayList arrayList = new ArrayList();
        arrayList.Add(42);        // Add an integer
        arrayList.Add("Hello");   // Add a string
        arrayList.Add(true);      // Add a boolean


        //int intValue = arrayList[0]  // by default arrayList[0] is returning the object so you need to type convert 

        int intValue = (int)arrayList[0]; // Cast to int
        string stringValue = (string)arrayList[1]; // Cast to string
        bool boolValue = (bool)arrayList[2]; // Cast to boolean

        Console.WriteLine("Integer: " + intValue);
        Console.WriteLine("String: " + stringValue);
        Console.WriteLine("Boolean: " + boolValue);


        //In summary, if you need a dynamic collection of elements with type safety and a wide range of methods for manipulation,
        //you should prefer generic collections like List<T> over ArrayList.

        /*
            1.	List<T> is a generic collection class in C#, allowing you to specify the type of elements it can hold.
            2.	It provides type safety and avoids the need for explicit casting.
            3.	It's part of the System.Collections.Generic namespace.
         */


        List<int> list = new List<int> { 1, 2, 3 };
        list.Add(5);
        //list.Add("John");
        Console.WriteLine(list);
        
        List<int> intList = new List<int>();
        List<string> stringList = new List<string>();
        List<bool> boolList = new List<bool>();

        intList.Add(42);            // Add an integer
        stringList.Add("Hello");    // Add a string
        boolList.Add(true);         // Add a boolean

        int intValue1 = intList[0];         // No casting needed
        string stringValue1 = stringList[0]; // No casting needed
        bool boolValue1 = boolList[0];     // No casting needed

        Console.WriteLine("Integer: " + intValue1);
        Console.WriteLine("String:  " + stringValue1);
        Console.WriteLine("Boolean: " + boolValue1);


        Console.ReadLine();
    }

}

