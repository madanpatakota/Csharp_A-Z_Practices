using System;

namespace GenericWhereClassExample_witoutNew
{
    // Repository without new() constraint
    class Repository<T> where T : class
    {
        // ❌ Problem: Cannot create object of T
        public T Create()
        {
            // return new T();  //❌ Compile-time error
            return null;
        }

        public void Save(T entity)
        {
            Console.WriteLine($"{typeof(T).Name} saved successfully");
        }
    }

    // Employee entity
    class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    // Student entity
    class Student
    {
        public int RollNo { get; set; }
        public string StudentName { get; set; }
    }

    class Program
    {
        static void Main()
        {
            Repository<Employee> empRepo = new Repository<Employee>();
            empRepo.Save(new Employee { Id = 101, Name = "Ravi" });

            Repository<Student> studentRepo = new Repository<Student>();
            studentRepo.Save(new Student { RollNo = 1, StudentName = "Anita" });
        }
    }
}

#region ❌ Problem Explanation

//Even though Employee and Student are classes, C# does not allow new T() because it is not sure whether T has a parameterless constructor.
//So object creation inside the repository is not possible.

#endregion