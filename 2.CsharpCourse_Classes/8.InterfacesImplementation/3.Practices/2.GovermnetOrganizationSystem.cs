using System;
namespace GovermnetOrganizationSystem
{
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
    interface IProvider
    {
        // Properties
        string RegistrationNumber { get; set; } 
        string CompanyType { get; set; }

        // Methods with different return types
        bool RegisterCompany(string companyName);
        decimal PayTaxes(decimal revenue);
        string FollowLaborLaws();
    }


    // Software Company implementing the government's rules
    class SoftwareCompany : IProvider
    {
        // Implementing properties
        public string RegistrationNumber { get; set; }
        public string CompanyType { get; set; }

        // Constructor to initialize properties
        public SoftwareCompany(string registrationNumber, string companyType)
        {
            this.RegistrationNumber = registrationNumber;
            this.CompanyType = companyType;
        }

        // Implement RegisterCompany method (bool return type)
        public bool RegisterCompany(string companyName)
        {
            Console.WriteLine($"{companyName} is successfully registered with the government.");
            return true; // Assume registration is always successful
        }

        // Implement PayTaxes method (decimal return type)
        public decimal PayTaxes(decimal revenue)
        {
            decimal taxAmount = revenue * 0.15m; // Assume 15% tax rate
            Console.WriteLine($"Taxes paid: ₹{taxAmount}");
            return taxAmount;
        }

        // Implement FollowLaborLaws method (string return type)
        public string FollowLaborLaws()
        {
            string compliance = "Complies with all labor laws, including fair wages and benefits.";
            Console.WriteLine(compliance);
            return compliance;
        }
    }

    //class InfrastructureOffice : IProvider { }

    //class RealEstateOffice : IProvider { }
    // Main program to test the implementation
    class Program
    {
        static void Main(string[] args)
        {
            // Create an instance of Software Company
            SoftwareCompany company = new SoftwareCompany("REG12345", "IT Services");

            IProvider provider = new SoftwareCompany("REG12345", "IT Services");

            // Access properties
            Console.WriteLine($"Company Type: {company.CompanyType}");
            Console.WriteLine($"Registration Number: {company.RegistrationNumber}");

            // Call methods
            bool isRegistered = company.RegisterCompany("TechSolutions Pvt. Ltd.");
            Console.WriteLine($"Registration Successful: {isRegistered}");

            decimal taxesPaid = company.PayTaxes(1000000); // Assume revenue of ₹10,00,000
            Console.WriteLine($"Tax Amount Paid: ₹{taxesPaid}");

            string laborCompliance = company.FollowLaborLaws();
            Console.WriteLine($"Labor Compliance: {laborCompliance}");
        }

    }
}
