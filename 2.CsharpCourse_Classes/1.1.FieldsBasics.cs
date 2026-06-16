using System;


/// <summary>
/// Class: A class in C# is a basic building block in object-oriented programming (OOP).A class groups related data and functions together. It acts as a template for creating objects, which are instances of the class. 
/// 
/// Object: An object is an instance of a class. It represents a specific example of the class and contains its own data and behavior.
/// 
/// Non-static classes can have both static and instance members.
/// 
/// A member can be a field, method, property, or constructor.
/// </summary>

// Here I am creating a File-related class for demo purposes
class FileDetails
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


    void ShowAllMessages()
    {
        Console.WriteLine($"FileName is {filename} , file Location : {filelocation} , fileSize : {filesize} , createdDate : {createddate}");

        //Console.WriteLine($"FileName is {this.filename} , file Location : {this.filelocation} , fileSize : {this.filesize} , createdDate : {this.createddate}");

        //For better format i am adding the + symbols
        Console.WriteLine(
                $"FileName is   : {this.filename}"     +
                $"file Location : {this.filelocation}"  +
                $"fileSize      : {this.filesize}"      +
                $"createdDate   : {this.createddate}"
            );
    }
    // Here I am not creating a static method.
    // Creating a non-static method.
    // Keep in mind the way how we are calling this method from the class
    void ShowMessage(string filename, string filelocation)
    {
        //filename 
        Console.WriteLine($"Hello, File name is {this.filename} and file location is {filelocation}");
        //Keep in mind this.filename means filename from File class . here this refers to the class Scope
    }

    static void ShowPDFFileHistory(string name, string createddate)
    {
        Console.WriteLine($"Hello, File name is {name} and created date is {createddate}");
    }

    static void ShowWordFileSize(string name, string filesize)
    {
        Console.WriteLine($"Hello, File name is {name} and file size is {filesize}");
    }

    static void ShowDetailsMessage(FileDetails file)
    {
        Console.WriteLine($"Hello, File name is {file.filename}, " +
                          $"file location is {file.filelocation}, " +
                          $"file size is {file.filesize}, " +
                          $"file created date is {file.createddate}");
    }

    static void Main()
    {
        //new FileDetails(). First the way how to call the members in the non-static class.

        FileDetails fileInstance = new FileDetails(); //Lets create the instance of the class. based on the instance 
        fileInstance.filename = "Employee1_Salary.pdf";
        fileInstance.filelocation = @"C:\Employees\Salaries";
        fileInstance.filesize = "1Kb";
        fileInstance.createddate = "Jan-01-2025";
        fileInstance.createdDateTime = DateTime.Now;

        Console.WriteLine($"Print the instance of class i.e. {fileInstance}");

        Console.WriteLine($"filename: {fileInstance.filename}");
        Console.WriteLine($"filelocation: {fileInstance.filelocation}");
        Console.WriteLine($"fileSize: {fileInstance.filesize}");
        Console.WriteLine($"createdDate: {fileInstance.createddate}");
        Console.WriteLine($"createdDateTime: {fileInstance.createdDateTime}");



        // If you create the class then only you can access the non-static members from the class
        fileInstance.ShowMessage("resume.docx", @"D:\Batch13\Resumes"); // passing the static values

        fileInstance.ShowMessage(fileInstance.filename, fileInstance.filelocation);

        // To get the static members, you can use the class name itself.
        ShowPDFFileHistory("HDFC Credit Card Statement.pdf", "May-10-2024");

        // Assign the values to the variables
        FileDetails file2 = new FileDetails();
        file2.filename = "VisualStudioCodeInstallationDocument.docx";
        file2.filesize = "10kb";

        // Taking the values from a member of the class
        FileDetails.ShowWordFileSize(file2.filename, file2.filesize); //you call by using the class itself also.

        // Passing the class itself as an argument.
        FileDetails file3 = new FileDetails();
        file3.filename = "Resume.docx";
        file3.filesize = "10kb";
        file3.filelocation = @"D:/Education/Resumes";
        file3.createddate = "May-01-2024";
        FileDetails.ShowDetailsMessage(file3);

        // The way how you can assign the values in a single statement
        FileDetails file4 = new FileDetails()
        {
            filename = "CreditCardStatement.pdf",
            createddate = "Mar-01-2024",
            filesize = "5kb",
            filelocation = @"C:/Downloads"
        };
        FileDetails.ShowDetailsMessage(file4);

        Console.ReadLine();
    }
}


/*
 * NOte : In next lession we will prepare the 2 classes and will see how we can access the members of one class from another class.
 * 
 * 1. Here you can call the static method with the class or without class . Thats No issue.
 * 2. non-static method you have to call by using the class ref called the object of the class.
 */