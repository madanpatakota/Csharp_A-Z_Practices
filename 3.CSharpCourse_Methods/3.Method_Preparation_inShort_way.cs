using System;
using System.Collections.Generic;
using System.Xml.Linq;

/*
    This program demonstrates different methods with varying class model return types and input parameters.
    1. A method that returns a single class model.
    2. A method that returns a list of class models.
    3. A method that takes a class model as input and returns a class model.
    4. A method that takes a list of class models as input and returns a list of class models.
*/

namespace Methods_PreparationInshortWay
{
    

    class Demo
    {
        public void PrintNumber()
        {
            Console.WriteLine($"Number is 10");
        }
        public static int Multiplication(int number)
        {
            return number * number;
        }
    }

    class Program
    {
        static void Main()
        {

            var printnumbers = () => { Console.WriteLine($"Number is 10"); };

            var result1 = Demo.Multiplication(10);
            Console.WriteLine(result1);

            var Multiplication = (int number) => { return number * number; };
            var result2 = Multiplication(10);
            Console.WriteLine(result2);


            var result3 = Demo.Multiplication(10);
            Console.WriteLine(result3);

            var L_Multiplication = (int number) => { return number * number; };
            var result4 = L_Multiplication(10);
            Console.WriteLine(result4);

            //Add <LangVersion>latest</LangVersion> code in .csproj under the PropertyGroup
        }

    }
}
