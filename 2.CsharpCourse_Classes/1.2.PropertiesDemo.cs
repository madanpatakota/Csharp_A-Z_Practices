using System;


/// <summary>
/// Class: A class in C# is a basic building block in object-oriented programming (OOP). It acts as a template for creating objects, which are instances of the class. A class groups related data and functions together.
/// 
/// Object: An object is an instance of a class. It represents a specific example of the class and contains its own data and behavior.
/// 
/// Non-static classes can have both static and instance members.
/// 
/// A member can be a field, method, property, or constructor.
/// </summary>

// Here I am creating a File-related class for demo purposes
class StudentResume
{
    /// <summary>
    /// Fields: Fields are variables that belong to a class. They represent the data that an object of the class can hold.
    /// </summary>
    string filename = "Ram_Resume.docx";
    //static string filename = "Ram_Resume.docx";
    string filelocation = @"D:\Students\Resumes";
    string filesize = "2Kb";
    string createddate = "Mar-01-2024";
    DateTime createdDateTime = DateTime.Now; //If you want to get the Latest Date you can use Datetime datatype 


    string FileName { get; set; }  // once if you design the get or set or get and set then that will become to the property of a class. Using property you can control the value. like assign and fetch
    string FileLocation { get; set; }
    string FileSize { get; set; }
    string CreatedDate { get; set; }
    string CreatedDateTime { get; set; }

    static void Main()
    {
        StudentResume studentResume = new StudentResume();
        studentResume.filename = "Employee1_Salary.pdf";
        studentResume.filelocation = @"C:\Employees\Salaries";
        studentResume.filesize = "1Kb";
        studentResume.createddate = "Jan-01-2025";
        studentResume.createdDateTime = DateTime.Now;

        Console.WriteLine($"Resume Details : {studentResume.filename}  - { studentResume.filelocation}");
    }
}


/*
 * NOte : In next lession we will prepare the 2 classes and will see how we can access the members of one class from another class.
 * 
 * 
 * 
 * 1. Here you can call the static method with the class or without class . Thats No issue.
 * 2. non-static method you have to call by using the class ref called the object of the class.
 */