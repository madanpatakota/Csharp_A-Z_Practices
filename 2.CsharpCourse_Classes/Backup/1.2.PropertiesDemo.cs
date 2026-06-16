using System;
using System.Runtime.CompilerServices;
using System.Xml.Linq;

class CreditCardBillSystem
{

    //Fields
    string filename = "Ram_CreditCard_March.pdf";
    string filelocation = @"D:\Bills\CreditCard";
    string filesize = "2Kb";


    //Naming Convention
    //string filename = "Ram_CreditCard_March.pdf";
    //string filelocation = @"D:\Bills\CreditCard";
    //string filesize = "2Kb";

    // Properties we have the control over the fields
    string Name      { get; } // Read-write property
    string Location  { get; set; } // Read-write property
    string FileSize { get; set; } // Read-write property


    CreditCardBillSystem()
    {
        Name = "Lakshmi_Statement_Mar.pdf"; // Show in immediate window.
        Location = "C://Downloads";
        FileSize = "2kb";
    }

    // Method
    void UpdateCreditCardStatement(string creditCardStatement , string location , string filesize)
    {
        //this.Name = creditCardStatement;

        this.Location = location;
        this.FileSize = filesize;
        Console.WriteLine($" Creditcard Statement of {filename} has been updated to {Name}.");
    }

    void DisplayCreditCardBillDetails()
    {
        Console.WriteLine($"Name: {Name}");
        Console.WriteLine($"Size: {FileSize}");
        Console.WriteLine($"Location: {Location}");
    }

    static void Main()
    {

        CreditCardBillSystem bill1 = new CreditCardBillSystem();
        bill1.UpdateCreditCardStatement("Lakshmi_Statement_Mar.pdf" , "C://Downloads" , "2kb");
        bill1.DisplayCreditCardBillDetails();

    }

}


/*First tell from normal methods then tell from constructor  . that will be good */