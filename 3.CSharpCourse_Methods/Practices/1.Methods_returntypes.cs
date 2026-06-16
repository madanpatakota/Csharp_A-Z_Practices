using System;

class Methods_returnTypes
{

    /* Method return types ********************************/
    /* Method return types are Two 
        * 1. void
        * 2. non-void
     */
    static void Main()
    {
        //Calling method....Void method
        //PrintMessage();

        string message1 = "Message";
        Console.WriteLine(message1);

        //Calling method....non void methods
        string message2 = GetMessage();
        Console.WriteLine(message2);

        //Calling method with input parameters(void)
        PrintCalculateAddition();

        

        Console.ReadLine();

        bool isValid = ReturnStatus();
        Console.WriteLine(isValid);

    }

    //void function
    static void PrintCalculateAddition()
    {
        int a = 10;
        int b = 20;
        Console.WriteLine("Addition is a and b is. I.e. ", a + b);
    }

    // Method with a string return type
    static string GetMessage()
    {
        return "Hello , Student welcome to c# Programming";
    }
  
    static string[] PrintCustomerNames()
    {
        string[] names = new string[3];
        names[0] = "Raj";
        names[1] = "Ravi";
        names[2] = "Rajesh";
        return names;
    }

   
    static bool ReturnStatus()
    {
        int a = 10;
        if (a == 10)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

}

