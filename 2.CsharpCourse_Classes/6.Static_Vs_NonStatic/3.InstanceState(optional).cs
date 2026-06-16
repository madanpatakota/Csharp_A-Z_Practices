using System;


namespace StaticNonStaticInstanceState
{
    // Static class
    // Static classes do not have instance state, meaning they cannot store data unique to individual instances. Non-static classes, on the other hand, can maintain instance state.

    //Static members belong to the class itself and are shared among all instances, while non-static members belong to individual instances of the class.

    public static class StaticClass
    {
        public static int staticCount = 0; // Static member to count static increments

        public static void IncrementStaticCount()
        {
            staticCount++;
        }

        public static int GetStaticCount()
        {
            return staticCount;
        }
    }

    // Non-static class
    public class NonStaticClass
    {
        public int instanceCount = 0; // Instance member to count instance increments

        public void IncrementInstanceCount()
        {
            instanceCount++;
        }

        public int GetInstanceCount()
        {
            return instanceCount;
        }
    }

    class Program
    {
        static void Main()
        {
            // Using the static class
            StaticClass.IncrementStaticCount(); // Increment static count
            StaticClass.IncrementStaticCount(); // Increment static count
            Console.WriteLine($"Static count: {StaticClass.GetStaticCount()}"); // Output: Static count: 2

            // Using the non-static class
            NonStaticClass instance1 = new NonStaticClass(); // Create instance 1
            instance1.IncrementInstanceCount(); // Increment instance count for instance 1
            Console.WriteLine($"Instance 1 count: {instance1.GetInstanceCount()}"); // Output: Instance 1 count: 1

            NonStaticClass instance2 = new NonStaticClass(); // Create instance 2
            instance2.IncrementInstanceCount(); // Increment instance count for instance 2
            Console.WriteLine($"Instance 2 count: {instance2.GetInstanceCount()}"); // Output: Instance 2 count: 1
        }
    }

}


/*
 * In this example:

StaticClass is a static class with a static member staticCount to count increments. This member is shared among all calls to IncrementStaticCount().
NonStaticClass is a non-static class with an instance member instanceCount to count increments. Each instance of NonStaticClass maintains its own instanceCount.
When using StaticClass, the staticCount is shared among all calls, resulting in a total count of 2 after two increments.
When using NonStaticClass, each instance (instance1 and instance2) maintains its own instanceCount, resulting in separate counts for each instance.
 * 
 */