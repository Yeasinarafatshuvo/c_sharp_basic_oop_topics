using System;

namespace CSharpBasicOOP.Topics
{
    // ==========================================
    // Topic: Static (Class, Method, Field, Constructor)
    // ==========================================

    /*
     * EXPLANATION:
     * 
     * 1. Static Member: Belongs to the CLASS itself, not to any specific object instance.
     *    - Shared among all instances.
     *    - Accessed via ClassName.MemberName.
     * 
     * 2. Static Class: 
     *    - Cannot be instantiated (cannot create 'new' object).
     *    - Can ONLY contain static members.
     *    
     * 3. Static Constructor:
     *    - Called AUTOMATICALLY before the first instance is created or any static member is referenced.
     *    - Used to initialize static data.
     *    - Cannot have access modifiers or parameters.
     */

    public static class StaticExamples
    {
        public static void Run()
        {
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("       Runing: Static Concepts Example    ");
            Console.WriteLine("------------------------------------------");

            // Accessing Static Variable
            // Note: Accessed via 'Counter' class, not an object.
            Counter.Count++;
            Counter.Count++;
            Console.WriteLine($"Current Count: {Counter.Count}");
            
            // Accessing Static Method
            Counter.PrintCount();

            // Demonstrating Static Constructor
            // It will run only ONCE when we first access 'Configuration'.
            Console.WriteLine($"App Name: {Configuration.AppName}");
            Console.WriteLine($"App Version: {Configuration.Version}");

            // Calling Utility method
            Console.WriteLine($"Sum: {MathUtility.Add(5, 10)}");
        }
    }

    // Regular class with static members
    public class Counter
    {
        // Static field - shared across all usages
        public static int Count = 0;

        // Static method
        public static void PrintCount()
        {
            Console.WriteLine($"Static Method says Count is: {Count}");
        }
    }

    // Class with Static Constructor
    public class Configuration
    {
        public static string AppName;
        public static string Version;

        // Static Constructor
        static Configuration()
        {
            Console.WriteLine("-> Static Constructor executing...");
            AppName = "MyOOPApp";
            Version = "1.0.0";
        }
    }

    // Static Class
    public static class MathUtility
    {
        public static int Add(int a, int b)
        {
            return a + b;
        }

        // public int Subtract(int a, int b) { ... } // ERROR: Cannot have instance methods in static class
    }
}
