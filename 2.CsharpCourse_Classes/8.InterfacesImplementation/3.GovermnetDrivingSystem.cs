using System;

// Define the contract (interface)

namespace GovermentDrivingSystem
{
    public interface IDrivingLicense
    {
        void Drive(); // Contract method for driving
        void FollowTrafficRules(); // Contract method for traffic rules
        void ShowLicense(); // Contract method for displaying license details
    }


    public class Driver : IDrivingLicense
    {
        string Name { get; set; }
        string LicenseNumber { get; set; }

        // Constructor to initialize driver details
        public Driver(string name, string licenseNumber)
        {
            Name = name;
            LicenseNumber = licenseNumber;
        }

        // Implement the Drive method
        public void Drive()
        {
            Console.WriteLine($"{Name} is driving a vehicle.");
        }

        // Implement the FollowTrafficRules method
        public void FollowTrafficRules()
        {
            Console.WriteLine($"{Name} is following traffic rules.");
        }

        // Implement the ShowLicense method
        public void ShowLicense()
        {
            Console.WriteLine($"Driver: {Name}, License Number: {LicenseNumber}");
        }

        // Method to simulate a violation
        public bool IsFollowingRules()
        {
            // Let's assume this checks whether the driver is compliant
            return true; // For simplicity, return true (no violations)
        }
    }

    // Implement the contract in a class
    public class CarDriver : IDrivingLicense
    {
        string Name { get; set; }
        string LicenseNumber { get; set; }

        public void GetCarDriverDetails()
        {

        }

        // Constructor to initialize driver details
        public CarDriver(string name, string licenseNumber)
        {
            Name = name;
            LicenseNumber = licenseNumber;
        }

        // Implement the Drive method
        public void Drive()
        {
            Console.WriteLine($"{Name} is driving a vehicle.");
        }

        // Implement the FollowTrafficRules method
        public void FollowTrafficRules()
        {
            Console.WriteLine($"{Name} is following traffic rules.");
        }

        // Implement the ShowLicense method
        public void ShowLicense()
        {
            Console.WriteLine($"Driver: {Name}, License Number: {LicenseNumber}");
        }

        // Method to simulate a violation
        public bool IsFollowingRules()
        {
            // Let's assume this checks whether the driver is compliant
            return true; // For simplicity, return true (no violations)
        }
    }

    public class Rider : IDrivingLicense
    {
        public void GetRiderDetails()
        {

        }
        public void Drive()
        {
            throw new NotImplementedException();
        }

        public void FollowTrafficRules()
        {
            throw new NotImplementedException();
        }

        public void ShowLicense()
        {
            throw new NotImplementedException();
        }
    }

    // The Government class verifies the implementation of the contract
    public class RTO
    {
        public void VerifyLicense(IDrivingLicense driver)
        {
            Console.WriteLine("Verifying driver's compliance...");
            // Call contract methods to ensure the driver complies
            driver.ShowLicense();
            driver.FollowTrafficRules();
            driver.Drive();

            Console.WriteLine("Verification complete. Driver is compliant.");
        }
    }

    // Usage example
    class Program
    {
        static void Main(string[] args)
        {
            // Create an instance of the driver
            Driver driver = new Driver("Ram", "DL0123456789");

            // Create an instance of the government
            RTO rto = new RTO();

            // Government verifies the driver
            rto.VerifyLicense(driver);
        }
    }
}


/*
 * 
 * Explanation of Roles:
Driver (Driver Class):
---------------------
Implements the contract (IDrivingLicense interface) and adheres to the rules.


Driving License (IDrivingLicense Interface):
-------------------------------------------
Acts as the contract specifying what methods must be implemented.


Government (Government Class):
---------------------------------
Verifies the driver’s compliance by calling the interface methods.


Key Takeaway:
The Government ensures that the Driver implements the Driving License contract properly, just like the real government ensures compliance with driving laws.
 */