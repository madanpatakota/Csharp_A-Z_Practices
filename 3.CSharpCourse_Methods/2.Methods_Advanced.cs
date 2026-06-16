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

namespace Methods_Advanced
{
    class Student
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string Subject { get; set; }
    }

    class StudentOperations
    {
        /// <summary>
        /// Returns a single student as a class model.
        /// </summary>
        public static Student GetStudent()
        {
            return new Student
            {
                Name = "Peter",
                Age = 21,
                Subject = "JavaScript"
            };
        }

        /// <summary>
        /// Returns a list of students as class models.
        /// </summary>
        public static Student[] GetStudents()
        {
            return new Student[]
            {
                new Student { Name = "Peter", Age = 21, Subject = "JavaScript" },
                new Student { Name = "Mohan", Age = 22, Subject = "TypeScript" },
                new Student { Name = "Chandra", Age = 23, Subject = "HTML" }
            };
        }

        /// <summary>
        /// Takes a student as input and returns the same student with updated details.
        /// </summary>
        public static Student UpdateStudent(Student student)
        {
            student.Subject = student.Subject + " - Advanced"; // Update subject
            return student;
        }

        /// <summary>
        /// Takes a list of students as input and returns the updated list of students.
        /// </summary>
        public static Student[] UpdateStudents(Student[] students)
        {
            foreach (var student in students)
            {
                student.Subject  = student.Subject + " - Advanced"; // Update subject for each student
            }
            return students;
        }
    }


    //Here in this video i will get the return type of class not like a number or integer

    // Here i am thinking that i want to pass student as a return type
    class Program
    {
        static void Main()
        {
            // Method 1: Return a single class model
            var singleStudent = StudentOperations.GetStudent();
            Console.WriteLine($"Single Student: {singleStudent.Name}, {singleStudent.Age}, {singleStudent.Subject}");

            // Method 2: Return a list of class models
            var studentList = StudentOperations.GetStudents();
            Console.WriteLine("List of Students:");
            foreach (var student in studentList)
            {
                Console.WriteLine($"{student.Name}, {student.Age}, {student.Subject}");
            }

            // Method 3: Take a class model as input and return an updated class model
            var updatedStudent = StudentOperations.UpdateStudent(new Student { Name = "John", Age = 20, Subject = "CSS" });
            Console.WriteLine($"Updated Student: {updatedStudent.Name}, {updatedStudent.Age}, {updatedStudent.Subject}");

            // Method 4: Take a list of class models as input and return an updated list of class models
            var updatedStudentList = StudentOperations.UpdateStudents(studentList);
            Console.WriteLine("Updated List of Students:");
            foreach (var student in updatedStudentList)
            {
                Console.WriteLine($"{student.Name}, {student.Age}, {student.Subject}");
            }

            Console.ReadLine();
        }
    }
}
