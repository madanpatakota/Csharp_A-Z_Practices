using System;
using System.Collections.Generic;

// Class representing a Software Company
namespace BuiltInDelegateAdvancedNamespace
{

    /*Taking func_action_predicate delegates */

    // Developer class representing an employee in the company
    class Developer
    {
        public string Name { get; set; }
        public int ExperienceYears { get; set; }
    }
    class SoftwareCompany
    {
        // Method to perform an action on each developer
        static void PerformActionOnDevelopers(List<Developer> developers, Action<Developer> developerAction)
        {
            foreach (var developer in developers)
            {
                developerAction(developer);
            }
        }

        // Method to filter developers based on a condition
        static List<Developer> FilterDevelopers(List<Developer> developers, Predicate<Developer> condition)
        {
            List<Developer> filteredDevelopers = new List<Developer>();

            foreach (var developer in developers)
            {
                if (condition(developer))
                {
                    filteredDevelopers.Add(developer);
                }
            }

            return filteredDevelopers;
        }

        // Method to perform a function on developers and return results
        static List<string> PerformFunctionOnDevelopers(List<Developer> developers, Func<Developer, string> developerFunction)
        {
            List<string> results = new List<string>();

            foreach (var developer in developers)
            {
                results.Add(developerFunction(developer));
            }

            return results;
        }

        static void Main()
        {
            // Sample list of software developers for testing
            List<Developer> developers = new List<Developer>
        {
            new Developer { Name = "John", ExperienceYears = 3 },
            new Developer { Name = "Jane", ExperienceYears = 5 },
            new Developer { Name = "Bob", ExperienceYears = 2 },
            new Developer { Name = "Alice", ExperienceYears = 4 },
        };

            // Action: Display the name of each developer
            Action<Developer> displayDeveloperName = developer =>
            {
                Console.WriteLine($"Developer Name: {developer.Name}");
            };

            Console.WriteLine("Action: Display Developer Names");
            PerformActionOnDevelopers(developers, displayDeveloperName);
            Console.WriteLine();



            // Predicate: Filter developers with more than 3 years of experience
            Predicate<Developer> moreThanThreeYearsPredicate = developer => developer.ExperienceYears > 3;

            Console.WriteLine("Predicate: Developers with More Than 3 Years of Experience");
            var experiencedDevelopers = FilterDevelopers(developers, moreThanThreeYearsPredicate);
            foreach (var developer in experiencedDevelopers)
            {
                Console.WriteLine($"Developer Name: {developer.Name}, Experience: {developer.ExperienceYears} years");
            }
            Console.WriteLine();



            // Func: Get a formatted string for each developer
            Func<Developer, string> formatDeveloperString = developer =>
            {
                return $"Name: {developer.Name}, Experience: {developer.ExperienceYears} years";
            };

            Console.WriteLine("Func: Formatted Strings for Developers");
            var formattedStrings = PerformFunctionOnDevelopers(developers, formatDeveloperString);
            foreach (var formattedString in formattedStrings)
            {
                Console.WriteLine(formattedString);
            }
        }
    }
}
