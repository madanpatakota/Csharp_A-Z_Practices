using System;
using System.Collections.Generic;

namespace HouseConstruction
{
    // Implement the interface for a SmallHouse
    class SmallHouse : IHouseContractor
    {
        public string ContractorName { get; set; }
        public double ProjectBudget { get; set; }
        public DateTime Deadline { get; set; }

        public SmallHouse(string contractorName, double projectBudget, DateTime deadline)
        {
            ContractorName = contractorName;
            ProjectBudget = projectBudget;
            Deadline = deadline;
        }

        public string PlanHouse()
        {
            return "Planning a 1-bedroom small house.";
        }

        public bool ConstructFoundation()
        {
            Console.WriteLine("Constructing foundation for Small House...");
            return true;
        }

        public int BuildStructure()
        {
            Console.WriteLine("Building structure with 1 floor...");
            return 1;
        }

        public string[] HandleInteriors()
        {
            Console.WriteLine("Handling interiors for Small House...");
            return  new string[] { "Basic Painting", "Simple Flooring" };
        }

        public void InspectConstruction()
        {
            Console.WriteLine($"Inspecting the construction progress for {ContractorName}...");
            Console.WriteLine($"Project Budget: {ProjectBudget}, Deadline: {Deadline.ToShortDateString()}");
            Console.WriteLine("Foundation status: Completed.");
            Console.WriteLine("Structure status: 80% completed.");
            Console.WriteLine("Interiors status: Pending.");
            Console.WriteLine("Inspection completed successfully.");
        }

        public double CompleteConstruction()
        {
            Console.WriteLine("Small house construction completed.");
            return ProjectBudget * 0.9; // Assuming 90% of the budget was used
        }
    }

    // Implement the interface for a BigHouse
    class BigHouse : IHouseContractor
    {
        public string ContractorName { get; set; }
        public double ProjectBudget { get; set; }
        public DateTime Deadline { get; set; }

        public BigHouse(string contractorName, double projectBudget, DateTime deadline)
        {
            ContractorName = contractorName;
            ProjectBudget = projectBudget;
            Deadline = deadline;
        }

        public string PlanHouse()
        {
            return "Planning a 5-bedroom big house.";
        }

        public bool ConstructFoundation()
        {
            Console.WriteLine("Constructing foundation for Big House...");
            return true;
        }

        public int BuildStructure()
        {
            Console.WriteLine("Building structure with 3 floors...");
            return 3;
        }

        public string[] HandleInteriors()
        {
            Console.WriteLine("Handling interiors for Big House...");
            return new string[] { "Premium Painting", "Luxury Flooring", "Custom Lighting" };
        }

        public void InspectConstruction()
        {
            Console.WriteLine($"Inspecting the Big House construction progress...");
            Console.WriteLine($"Contractor: {ContractorName}");
            Console.WriteLine("Foundation: Completed.");
            Console.WriteLine("Structure: 75% completed.");
            Console.WriteLine("Interiors: Luxury interiors not started yet.");
            Console.WriteLine("Inspection for Big House completed.");
        }

        public double CompleteConstruction()
        {
            Console.WriteLine("Big house construction completed.");
            return ProjectBudget; // Assume full budget is used
        }
    }

    // Test the implementation
    class Program
    {
        static void Main(string[] args)
        {
            // Small house construction
            IHouseContractor smallHouse = new SmallHouse("John Doe", 1000000, new DateTime(2025, 6, 30));
            Console.WriteLine($"Small House - Contractor: {smallHouse.ContractorName}");
            Console.WriteLine(smallHouse.PlanHouse());
            smallHouse.ConstructFoundation();
            smallHouse.BuildStructure();
            Console.WriteLine($"Interiors: {string.Join(", ", smallHouse.HandleInteriors())}");
            smallHouse.InspectConstruction();
            Console.WriteLine($"Final Cost: {smallHouse.CompleteConstruction()}");

            Console.WriteLine("\n");

            // Big house construction
            IHouseContractor bigHouse = new BigHouse("Jane Smith", 5000000, new DateTime(2026, 12, 31));
            Console.WriteLine($"Big House - Contractor: {bigHouse.ContractorName}");
            Console.WriteLine(bigHouse.PlanHouse());
            bigHouse.ConstructFoundation();
            bigHouse.BuildStructure();
            Console.WriteLine($"Interiors: {string.Join(", ", bigHouse.HandleInteriors())}");
            bigHouse.InspectConstruction();
            Console.WriteLine($"Final Cost: {bigHouse.CompleteConstruction()}");
        }
    }
}

/*
 * 
 * Explnation about the program.
 * 
 * 
 * Purpose
 * -------
 * The code models a house construction process using an interface (IHouseContractor) and two classes (SmallHouse and BigHouse) to represent two types of house construction.
 *
 * Key Components
 * --------------
 * IHouseContractor Interface:
 * - Defines a contract with methods and properties that all house contractors must implement (e.g., PlanHouse, ConstructFoundation, CompleteConstruction).
 *
 * SmallHouse Class:
 * - Implements the IHouseContractor interface.
 * - Represents the construction of a small house (1 floor, basic interiors, 90% budget usage).
 *
 * BigHouse Class:
 * - Implements the IHouseContractor interface.
 * - Represents the construction of a big house (3 floors, luxury interiors, full budget usage).
 *
 * Program Class:
 * - Acts as the main controller (main thread).
 * - Simulates the construction process for both SmallHouse and BigHouse by invoking interface methods like PlanHouse, InspectConstruction, etc.
 *
 * Execution Flow
 * --------------
 * - A SmallHouse and a BigHouse are created with details like contractor name, budget, and deadline.
 * - The program invokes methods (e.g., ConstructFoundation, BuildStructure) for each house.
 * - Results such as construction progress and final cost are displayed.
 */