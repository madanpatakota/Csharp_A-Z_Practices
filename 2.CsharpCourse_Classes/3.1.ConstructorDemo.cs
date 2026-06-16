using System;




// What is constructor
// Constructor is a special method that is used to initialize objects. It is called when an instance of the class is created.

class FileDetailsConstructors
{
    //// Fields to store file properties
    //string filename; // fileName field
    //string filelocation; // fileLocation field
    //string filesize; // fileSize field
    //string createddate; // createdDate field

    string filename = "Student1_Resume.docx";
    string filelocation = @"D:\Students\Resumes";
    string filesize = "2Kb";
    string createddate = "Mar-01-2024";
    DateTime createdDateTime = DateTime.Now; //If you want to get the Latest Date you can use Datetime datatype 


    /// <summary>
    /// Default Constructor: Initializes a new instance of the file class with default values.
    /// </summary>
    public FileDetailsConstructors()
    {
        Console.WriteLine("File object created");
        this.filename = "Employee1_Salary.pdf";
        this.filelocation = @"C:\Employees\Salaries";
        this.filesize = "1Kb";
        this.createddate = "Jan-01-2025";
        this.createdDateTime = DateTime.Now;
    }

    /// <summary>
    /// Parameterized Constructor: Initializes a new instance of the file class with specified values.
    /// </summary>
    /// <param name="filename">Name of the file</param>
    /// <param name="filelocation">Location of the file</param>
    /// <param name="filesize">Size of the file</param>
    /// <param name="createddate">Creation date of the file</param>
    public FileDetailsConstructors(string filename, string filelocation, string filesize, string createddate)
    {
        // Here 'this' refers to the current instance of the class
        this.filename = filename;
        this.filelocation = filelocation;
        this.filesize = filesize;
        this.createddate = createddate;

    }

    /// <summary>
    /// Method to display the file details
    /// </summary>
    public void DisplayFileDetails()
    {
        Console.WriteLine($"Filename: {this.filename}"); // this keyword use in the non staic methods only 
        Console.WriteLine($"Filelocation: {this.filelocation}");
        Console.WriteLine($"Filesize: {this.filesize}");
        Console.WriteLine($"Createddate: {this.createddate}");
    }

    static void Main()
    {
        // Creating an instance of the file class using the default constructor
        FileDetailsConstructors file1 = new FileDetailsConstructors();
        file1.DisplayFileDetails();
        //Here we cannot directly take the fields here because those are non-static 
        //if you want to access then convert those fileds into static
        //Console.WriteLine($"Filename: {this.filename}");
        //Console.WriteLine($"Filelocation: {this.filelocation}");
        //Console.WriteLine($"Filesize: {this.filesize}");
        //Console.WriteLine($"Createddate: {this.createddate}");

        Console.WriteLine("*************CheckPoint - 1***************");

        Console.WriteLine("*************CheckPoint - 2***************");
        // Creating an instance of the file class using the parameterized constructor
        FileDetailsConstructors file2 = new FileDetailsConstructors("CreditCardStatementMarch.pdf", "C:\\", "5kb", "1-Mar-2025");
        file2.DisplayFileDetails();
    }
}





