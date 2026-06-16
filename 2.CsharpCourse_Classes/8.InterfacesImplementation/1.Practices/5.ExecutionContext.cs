using Companies;
using InterfaceInitilizationStage;
using MotorVehicles;

namespace Interfacenamespace
{
    internal class ExecutionContext
    {
        static void Main(string[] args)
        {
            ICompanyService motorcompanyService = new MotorsCompany();
            motorcompanyService.GetEmployeesList();
            //motorcompanyService.GetLocation();

            ICompanyService softwarecompanyService = new SofwareWareCompnay();
            softwarecompanyService.GetEmployeesList();
            //softwarecompanyService.GetLocation();

            /*
                Two ways you can get the all the members of the class here.
                ------------------------------------------------------------
                1.create the instance of the class here . Already we are aware . 
                2.Casting the class for calling their own methods. Here you have to take the interface for casting the class.

                If you are confusion about 2nd approach you can follow the first approach
                In the second approach both interface and class should be in relationship.
            */

            ((MotorsCompany)motorcompanyService).GetEmployeesList(); // Casting the class for calling their own methods
            //((MotorsCompany)motorcompanyService).GetLocation();
           
            ((SofwareWareCompnay)softwarecompanyService).GetEmployeesList(); // Casting the class for calling their own methods
            ((SofwareWareCompnay)softwarecompanyService).GetEmployeeLocationList();// Casting the class for calling their own methods
            ((SofwareWareCompnay)softwarecompanyService).GetProjectNamesList();// Casting the class for calling their own methods


        }
    }
}
