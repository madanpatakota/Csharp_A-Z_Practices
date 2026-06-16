using System;

class ConstReadonlyExample
{
    const double pi = 3.14159;
    // Compile-time constant, shared across all instances (implicitly static)
    const string MisardCompanySlogan = "Be MAD , Step Forward";

    // Runtime constant, unique to each object, assigned through the constructor
    //readonly string createddate  = "12-12-2010";
    readonly string createddate;

    //string str;

    public ConstReadonlyExample(string createdDate)
    {
        // Assign value to readonly field during object creation
        createddate = createdDate;
    }

    public void DisplayFileInfo()
    {
       // str 
        Console.WriteLine($"File Extension: {MisardCompanySlogan}");
        Console.WriteLine($"Created Date: {createddate}");
    }

    static void Main(string[] args)
    {
       // str
        
        // Creating first file object with a specific created date
        ConstReadonlyExample file1 = new ConstReadonlyExample("10-10-2025");
        file1.DisplayFileInfo();

        Console.WriteLine();

        // Creating second file object with a different created date
        ConstReadonlyExample file2 = new ConstReadonlyExample("01-01-2023");
        file2.DisplayFileInfo();

        // Uncommenting the below line will cause an error because FileExtension is a constant:
        // FileExtension = ".txt";  // Compile-time error: Constant values cannot be changed

        // Uncommenting the below line will cause an error because readonly fields cannot be reassigned:
        // file1.createddate = "15-12-2023";  // Compile-time error: Readonly fields can only be assigned during declaration or in a constructor
    }
}

/* Key Points
   -----------
 *  1. const is a compile-time constant: The value must be assigned at declaration and cannot change.
 *  2. readonly is a runtime constant: The value can be assigned during declaration or in a constructor but cannot be modified afterward.
 *  3. Flexibility : const is used for values that never change, like Pi (3.14) or a file extension (.docx).
                  readonly is used for values that are set when an object is created, like a file's creation date, and can't be changed later.
 */
