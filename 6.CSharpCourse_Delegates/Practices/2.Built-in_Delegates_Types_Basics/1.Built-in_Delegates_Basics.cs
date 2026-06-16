using System;


/** Now we will check what are few and important built-in delegates in csharp...
 * func , action , predicate 
   
   and keep in my the way you are represening the method in simple manner is called lambda
 */

namespace BuiltinDelegateBasicsNameSpace
{
    internal class Program
    {

        private delegate int delresult(int y);

        // 1 way you will get the result
        public static int GetEmployeeID(int EmployeeID)
        {
            return EmployeeID;
        }
       

        public static void Main()
        {

            int EmployeeID = GetEmployeeID(101001);
            Console.WriteLine("EmployeeID is" , EmployeeID);


            delresult del = delegate (int x) { return x; }; //Here i am gry
            //here delresult is taking int as input argument and return the value. So same bevaviour you can
            //acheive by func built-in delegate

            //Func delegate take any value as  input and return any value as output. 


            //We know delegate which represents anonomous method. So now i can replace 
            //delegate key word with arrow function. Arrow function is nothing but lambda expression .

            // Lambda expression is nothing but making anomous method in simple manner by using arrow symbol

            //3nd way you get the same resulut <by using anonmous method by using delegate
            Func<int,int> getFunc =  delegate(int x) { return x; };
            int value_1 = getFunc(101001);
            Console.WriteLine("Value 1 holds the int value", value_1);


            //3 way you get the same resulut by using Lambda expression by using built-in delegate
            Func<int, int> getFuncLambda = (x) => { return x; };
            
            int value_2 = getFuncLambda(101001);
            Console.WriteLine("Value 1 holds the int value", value_2);

            Console.ReadLine();


        }

    }
}
