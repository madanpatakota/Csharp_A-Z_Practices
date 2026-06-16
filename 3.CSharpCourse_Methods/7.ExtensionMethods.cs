using System;


/*Extension Method : (PPT Available)
 * ------------------
 * An extension method in C# allows you to add new functionality to an existing class without modifying its source code. It is defined as a static method in a static class and uses the this keyword for the first parameter.
 * 
Syntax:
-------
An extension method is a static method defined in a static class. 
The first parameter of the method specifies the type being extended, preceded by the this keyword.
 */


/* we had a discussion about static class right . so that static class i will use here in this concept*/

namespace PhoneSystem
{


    /// <summary>
    /// A basic smartphone
    /// </summary>
    public class Smartphone
    {
        public string Brand { get; set; }

        /// <summary>
        ///  Make a call in Mobile  is a default feature and now lets design with void method 
        /// </summary>
        /// <param name="number"></param>
        public void MakeCall(string number)
        {
            Console.WriteLine($"Calling {number} from {Brand} smartphone.");
        }
    }


    /// <summary>
    /// Extension methods for the Smartphone class
    /// </summary>
    public static class SmartphoneExtensions
    {
        /// <summary>
        ///  Here TrackFitness is a extension method for the SmartPhone and it is a static method and we are passing the phone object as a parameter
        ///  So that we can call this method using the object of the SmartPhone class
        /// </summary>
        /// <param name="phone"></param>
        public static void TrackFitness(this Smartphone phone)
        {
            Console.WriteLine($"The {phone.Brand} smartphone is tracking fitness now!");
        }

        /// <summary>
        /// Here PlayGame is a extension method for the SmartPhone and it is a static method .
        /// So that we can call this method using the object of the SmartPhone class and we can pass the game name as a parameter
        /// </summary>
        /// <param name="phone"></param>
        /// <param name="gameName"></param>
        public static void PlayGame(this Smartphone phone, string gameName)
        {
            Console.WriteLine($"Playing {gameName} on the {phone.Brand} smartphone.");
        }



        /// <summary>
        /// Main method to test the extension methods
        /// </summary>

        public static void Main()
        {
            Smartphone myPhone = new Smartphone { Brand = "Pixel" };

            // Regular method
            myPhone.MakeCall("1234567890");

            // Extension methods
            myPhone.TrackFitness();
            myPhone.PlayGame("Chess");
        }
    }
}

#region  Explanation
/* Explanation
 *  
 *  1. In this code snippet, we have a Smartphone class with a MakeCall method.
 *  2. We then define an extension method for the Smartphone class called TrackFitness, which simulates tracking fitness on the smartphone.
 *  3. Diff between Regular method and Extension method is that we are using the "this" keyword in the extension method.
 *  4. We also define another extension method called PlayGame, which simulates playing a game on the smartphone.
 *  5. In the Main method, we create an instance of the Smartphone class and call the regular MakeCall method, as well as the extension methods TrackFitness and PlayGame.
 *  6. The output of the program will be: Calling 1234567890 from Pixel smartphone. The Pixel smartphone is tracking fitness now! Playing Chess on the Pixel smartphone.
 */
#endregion