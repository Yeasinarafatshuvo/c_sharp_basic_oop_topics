using System;

namespace CSharpBasicOOP.Topics
{
    // ==========================================
    // Topic: Casting (Type Conversion)
    // ==========================================

    /*
     * EXPLANATION:
     * 
     * 1. Upcasting: Converting Derived -> Base (Implicit, Safe).
     * 2. Downcasting: Converting Base -> Derived (Explicit, potentially unsafe).
     * 
     * 3. 'is' operator: Checks if an object is compatible with a given type. Returns bool.
     * 4. 'as' operator: Tries to cast. Returns null if failed (instead of crashing).
     */

    public static class CastingExample
    {
        public static void Run()
        {
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("       Runing: Casting ('is' and 'as')    ");
            Console.WriteLine("------------------------------------------");

            Fruit f = new Apple(); // Upcasting (Implicit)
            Console.WriteLine("Upcast successful.");

            // Downcasting (Explicit)
            Apple a = (Apple)f; 
            Console.WriteLine("Downcast (Explicit) successful.");
            a.SayApple();

            // Unsafe Downcasting
            Fruit orange = new Orange();
            // Apple badApple = (Apple)orange; // ERROR at Runtime: InvalidCastException

            // Safe Casting with 'as'
            Apple safeApple = orange as Apple; // Returns null if failed
            if (safeApple != null)
            {
                Console.WriteLine("Cast succeeded (as).");
            }
            else
            {
                Console.WriteLine("Cast failed (as) - returned null.");
            }

            // Type Checking with 'is'
            if (orange is Orange)
            {
                Console.WriteLine("Yes, it is an Orange.");
                // Pattern matching (C# 7+)
                // if (orange is Orange o) { o.SayOrange(); }
            }
        }
    }

    public class Fruit { }
    
    public class Apple : Fruit 
    {
        public void SayApple() => Console.WriteLine("I am an Apple.");
    }
    
    public class Orange : Fruit 
    {
        public void SayOrange() => Console.WriteLine("I am an Orange.");
    }
}
