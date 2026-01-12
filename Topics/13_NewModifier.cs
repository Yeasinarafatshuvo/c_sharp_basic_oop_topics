using System;

namespace CSharpBasicOOP.Topics
{
    // ==========================================
    // Topic: New Modifier (Method Hiding / Shadowing)
    // ==========================================

    /*
     * EXPLANATION:
     * 
     * 1. Method Hiding ('new'):
     *    - Allows you to define a method in a derived class with same name as in base class
     *      WITHOUT overriding it (even if base method is not virtual).
     *    - It "hides" the base implementation for the derived class.
     *    
     * 2. Difference from Override:
     *    - Override: Runtime polymorphism (Base reference -> Derived method).
     *    - New: Compile-time binding (Base reference -> Base method).
     */

    public static class NewModifierExample
    {
        public static void Run()
        {
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("       Runing: New Modifier Example       ");
            Console.WriteLine("------------------------------------------");

            Console.WriteLine("-- Using Derived Reference --");
            SpecialCamera sc = new SpecialCamera();
            sc.TakePhoto(); // Calls Derived (New)

            Console.WriteLine("\n-- Using Base Reference --");
            // IMPORTANT:
            // Pointing Base Reference to Derived Object
            Camera c = sc; 
            c.TakePhoto(); // Calls BASE method! (Because it's hidden, not overridden)
        }
    }

    public class Camera
    {
        public void TakePhoto()
        {
            Console.WriteLine("Camera: Click!");
        }
    }

    public class SpecialCamera : Camera
    {
        // Hiding the base method using 'new'
        public new void TakePhoto()
        {
            Console.WriteLine("SpecialCamera: Fancy Click with Filter!");
        }
    }
}
