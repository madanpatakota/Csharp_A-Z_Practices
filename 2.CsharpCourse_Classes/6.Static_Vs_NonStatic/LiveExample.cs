using movie_news;
using System;


namespace movie_news {

    /// <summary>
    /// Think that about Avathar movie news.
    /// Director class with static and non-static members to demonstrate the difference between static and non-static members.
    /// </summary>
    public class Director
    {
        // Static Members (Direct Call)
        public static string LeadActor = "Jakes";
        public static string Cinematographer = "Fiore";

        public static void CallLeadActor()
        {
            Console.WriteLine($"Calling Lead Actor: {LeadActor}");
        }

        public static void CallCinematographer()
        {
            Console.WriteLine($"Calling Cinematographer: {Cinematographer}");
        }

        // Non-Static Members (Indirect Call)
        public string JuniorTechnician { get; set; }
        public string lightingAssistant { get; set; }

        public Director(string technician, string LightingAssistant)
        {
            this.JuniorTechnician = technician;
            this.lightingAssistant = LightingAssistant;
        }

        public void CallJuniorTechnician()
        {
            Console.WriteLine($"Calling Junior Technician: {JuniorTechnician}");
        }

        public void CallLightingAssistant()
        {
            Console.WriteLine($"Calling LightingAssistant: {this.lightingAssistant}");
        }
    }

    // Usage
    class Program
    {
        static void Main(string[] args)
        {
            // Direct calls (Static Members)
            Console.WriteLine("Static Members (Direct Call):");
            Director.CallLeadActor();
            Director.CallCinematographer();

            // Indirect calls (Non-Static Members)
            Console.WriteLine("\nNon-Static Members (Indirect Call):");
            Director assistantDirector = new Director("Emily", "Clerk");
            assistantDirector.CallJuniorTechnician();
            assistantDirector.CallLightingAssistant();
        }
    }

}

/*
Explanation:
================

Imagine that you are working on a movie project and you have a Director class with static and non-static members to demonstrate the difference between static and non-static members.

Scenario 1:
Imagine that the compiler is like the producer of the movie project. The producer wants to know the Lead Actor and Cinematographer for the movie project, so producer can call them directly through the Director.

Scenario 2:
Imagine that the compiler is like the producer of the movie project. The producer wants to know the Junior Technician and Extra for the movie project, so they can call them through the Associate Director(Imagine like a proxy), who is the assistant director of the Director.

Static Members (Direct Call):
-----------------------------
LeadActor and Cinematographer are universal roles here.
These are accessed directly through the class name (Director.CallLeadActor()), without creating an instance of the Director class.

Non-Static Members (Indirect Call):
-----------------------------------
JuniorTechnician and Extra are specific to an instance of the Director class.
You must create an object (assistantDirector) to access and call these members.
*/