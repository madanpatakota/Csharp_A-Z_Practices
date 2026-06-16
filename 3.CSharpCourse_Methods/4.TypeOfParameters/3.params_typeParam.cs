using System;

namespace ParamsParameter_Example
{
    class StudentMarks
    {
        static void Main()
        {
            // Student marks with different number of subjects
            CalculateTotalMarks("Ravi", 80, 75, 90);
            CalculateTotalMarks("Kumar", 60, 70, 65, 85, 88);
        }

        // params allows variable number of marks
        static void CalculateTotalMarks(string studentName, params int[] marks)
        {
            int total = 0;

            foreach (int mark in marks)
            {
                total += mark;
            }

            Console.WriteLine($"Student Name : {studentName}");
            Console.WriteLine($"Total Marks  : {total}");
            Console.WriteLine();
        }
    }
}


#region

//The params parameter is used when the number of inputs is not fixed at compile time.
//It allows passing multiple values without creating an array manually.
//Inside the method, the values are automatically handled as an array.

#endregion