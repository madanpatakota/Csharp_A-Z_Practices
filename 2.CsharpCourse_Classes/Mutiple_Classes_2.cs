using System;


// creating the 3 classes without no relationship.
// Here Keep in mind that Employee is a kind of core entity which represents any kind of employee in the organization.
class Employee
{
    public string Name { get; set; }
    public double Salary { get; set; }

    // Virtual method
    public virtual void DisplayInfo()
    {
        Console.WriteLine($"Name: {Name}, Salary: {Salary:C}");
    }
}

// Here keep in mind that Manager is Employee of the office
class Hospital
{
    public string Name { get; set; }
    public double YearlyRevenue { get; set; }
    public string Location { get; set; }
    
    public void DisplayInfo()
    {
        Console.WriteLine($"Manager - Name: {Name}, YearlyRevenue: {YearlyRevenue:C}, Location: {Location}");
    }
}

class Movie
{
    public string Name { get; set; }
    public double Location { get; set; }
   
    public void DisplayInfo()
    {
        Console.WriteLine($"Movie - Name: {Name}, Location: {Location:C}");
    }
}

class Developer
{
    public string Name { get; set; }
    public double Salary { get; set; }
    public string ProgrammingLanguage { get; set; }
    public void DisplayInfo()
    {
        Console.WriteLine($"Developer - Name: {Name}, Salary: {Salary:C}, Language: {ProgrammingLanguage}");
    }

   
}

//Actually in the real time enviornment you shouldnot maintain the multipliclasses into the single unit
// So create the each class for each file..

// Same way i want to split the 3 classes into different files . So take the Namespace

//if you are not take namespace then global namespace will be created for the class
class ExecutionCalls
{
    public static void Main()
    {
        /* Do you think below are really relavant to the Developer class */
        Employee employee = new Employee();
        Hospital manager = new Hospital();
        Movie movie = new Movie();
    }
}

/*Note : Please do't create the multiple classes at same file. 
 * Each file is for single class*/