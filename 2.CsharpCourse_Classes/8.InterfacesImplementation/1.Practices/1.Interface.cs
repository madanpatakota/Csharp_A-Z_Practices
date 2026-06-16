#region what is interface ?
/*
 * what is interface?
 * An interface in C# defines a contract specifying methods, properties, and events that implementing classes must provide, promoting code flexibility and polymorphic behavior.
 * 
 * 
 * If you refer the interface to the class then you should use the interface members
 * 
 */
#endregion



/*Here Interfacenamespace container contains the 2 interfaces*/
namespace InterfaceInitilizationStage
{
    interface ICompanyService
    {
        void GetEmployeesList();
        void GetEmployeeLocationList();
    }

    interface IVehicleService
    {
        string vehicleName { get;  }
        void Start();   // Method for starting the vehicle
        void Stop();    // Method for stopping the vehicle
    }
}