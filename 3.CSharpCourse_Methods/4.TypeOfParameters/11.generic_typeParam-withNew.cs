using System;

namespace GenericWhereClassExample_withnew
{
    // Repository WITH class + new() constraint
    class Repository<T> where T : class, new()
    {
        // ✅ Now object creation is allowed
        public T Create()
        {
            return new T();
        }

        public void Save(T entity)
        {
            Console.WriteLine($"{typeof(T).Name} saved successfully");
        }
    }

    class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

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
            Employee emp = empRepo.Create();
            emp.Id = 101;
            emp.Name = "Ravi";
            empRepo.Save(emp);

            Repository<Student> studentRepo = new Repository<Student>();
            Student stu = studentRepo.Create();
            stu.RollNo = 1;
            stu.StudentName = "Anita";
            studentRepo.Save(stu);
        }
    }
}


#region

//Without new(), a generic class cannot create objects because C# does not know how to construct type T.
//By adding new(), we guarantee that the entity has a public parameterless constructor, so new T() becomes valid.
//This is why repositories, factories, and frameworks always use where T : class, new().
#endregion