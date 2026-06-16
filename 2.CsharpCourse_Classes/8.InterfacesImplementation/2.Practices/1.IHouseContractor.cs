using System;


namespace HouseConstruction
{

    #region what is interface ?
    /*
     * what is interface?
     * An interface in C# defines a contract specifying methods, properties, and events that implementing classes must provide, promoting code flexibility and polymorphic behavior.
     * 
     * 
     * Note : Once if you refer the interface to the class then you should use All the interface members
     * 
     */
    #endregion
    public interface IHouseContractor
    {
        // Property to get or set the name of the contractor
        string ContractorName { get; set; }
        // Property to get or set the budget for the project
        double ProjectBudget { get; set; }
        // Property to get or set the deadline for the project
        DateTime Deadline { get; set; }

        // Method to plan the house construction
        string PlanHouse();
        // Method to construct the foundation of the house
        bool ConstructFoundation();
        // Method to build the structure of the house
        int BuildStructure();
        // Method to handle the interior work of the house
        string[] HandleInteriors();
        // Method to inspect the construction of the house
        void InspectConstruction();
        // Method to complete the construction and return the final cost
        double CompleteConstruction();

    }
}
