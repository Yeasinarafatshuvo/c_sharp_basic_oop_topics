using System;

namespace CSharpBasicOOP.Topics
{
    // ==========================================
    // Topic: Virtual & Override (Polymorphism)
    // ==========================================

    /*
     * EXPLANATION:
     * 
     * 1. Virtual Method:
     *    - A method in base class that provides a default implementation but ALLOWS overriding.
     *    - Marked with 'virtual'.
     *    
     * 2. Override Method:
     *    - A method in derived class that changes the implementation of the base virtual method.
     *    - Marked with 'override'.
     *    
     * 3. Runtime Polymorphism:
     *    - Which method called is determined at RUNTIME based on the actual object type, 
     *      not the reference type.
     */

    public static class VirtualOverrideExample
    {
        public static void Run()
        {
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("       Runing: Virtual & Override Example ");
            Console.WriteLine("------------------------------------------");

            BasePrinter baseP = new BasePrinter();
            baseP.Print(); // Calls Base Print

            DerivedPrinter derivedP = new DerivedPrinter();
            derivedP.Print(); // Calls Derived Print

            // POLYMORPHISM IN ACTION
            // Reference is BasePrinter, but Object is DerivedPrinter
            BasePrinter polyP = new DerivedPrinter();
            polyP.Print(); // Calls Derived Print because of 'override' logic
        }
    }

    public class BasePrinter
    {
        // 'virtual' means: "you can change this if you want"
        public virtual void Print()
        {
            Console.WriteLine("BasePrinter: Printing...");
        }
    }

    public class DerivedPrinter : BasePrinter
    {
        // 'override' means: "I am changing this specific method from my parent"
        public override void Print()
        {
            Console.WriteLine("DerivedPrinter: Printing differently!");
        }
    }
}
