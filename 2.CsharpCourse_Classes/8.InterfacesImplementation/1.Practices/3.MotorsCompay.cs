
using InterfaceInitilizationStage;
using System;

namespace MotorVehicles
{
    internal class MotorsCompany : ICompanyService
    {
        public void GetEmployeesList()
        {
            Console.WriteLine("Employees List is available i.e. 100 ");
        }

        public void GetEmployeeLocationList()
        {
            Console.WriteLine("Location is available i.e. Hyderabad ");
        }

    }
}
