using InterfaceInitilizationStage;
using System;

namespace Companies
{
    internal class SofwareWareCompnay : ICompanyService
    {
        public void GetEmployeesList()
        {
            string[] employees = { "John", "Peter" };

            Console.WriteLine(employees);
        }

        public void GetEmployeeLocationList()
        {
            string location = "NewYork";
            Console.WriteLine($"{location}");
        }


        // Adding additional member in the class irrespective of the interface
        public string[] GetProjectNamesList()
        {
            return new string[] { "Project1", "Project2" };
        }
    }

    class ProgramSoftwareCompany
    {
        static void Main()
        {
            ICompanyService companyService = new SofwareWareCompnay(); // Creating instance of the class that implements the ICompanyService interface
            companyService.GetEmployeesList(); // Calling the GetEmployeesList method
            companyService.GetEmployeeLocationList();// Calling the GetEmployeeLocationList method

            //companyService.GetProjectNamesList(); // This line will not compile because the GetProjectNamesList method is not part of the ICompanyService interface
        }

    }
}
